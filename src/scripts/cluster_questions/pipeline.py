import json
import logging
import random
from dataclasses import dataclass
from pathlib import Path
from typing import Dict, List, Any, Optional, Tuple

from sklearn.cluster import KMeans
from sklearn.metrics import silhouette_score
from sklearn.exceptions import ConvergenceWarning
import warnings
import numpy as np
import pyodbc 

from utils.file_utils import load_json, save_json
from utils.text_processing import preparar_texto_para_embedding, format_question_for_llm
from utils.config import CLUSTERING_CONFIG, OUTPUT_DIR, get_connection_string 
from utils.openai_client import OpenAIClient
 # from utils.clustering import QuestionClusterer  # removido: não utilizado

logger = logging.getLogger(__name__)


@dataclass
class ClusterResult:
    cluster_id: int
    question_indices: List[int]
    tags: List[str]


def _load_all_questions_from_output(output_dir: Path) -> List[Dict[str, Any]]:
    questions: List[Dict[str, Any]] = []
    if not output_dir.exists():
        raise FileNotFoundError(f"Diretório de saída não encontrado: {output_dir}")

    # Carrega todos os arquivos JSON de questões (formato lista)
    for json_file in sorted(output_dir.glob("*.json")):
        # Evitar retroalimentação: ignore arquivos já clusterizados
        if json_file.name.startswith("clustered"):
            continue
        try:
            data = load_json(json_file)
            if isinstance(data, dict) and 'questions' in data:
                questions.extend(data['questions'])
            elif isinstance(data, list):
                # Garantir tipo esperado (lista de dicts)
                questions.extend([q for q in data if isinstance(q, dict)])
            else:
                logger.debug("Ignorando %s (formato desconhecido)", json_file.name)
        except Exception as e:
            logger.warning("Falha ao ler %s: %s", json_file.name, e)

    if not questions:
        raise RuntimeError("Nenhuma questão encontrada em output/ para clusterização.")

    return questions


def _prepare_texts(questions: List[Dict[str, Any]], include_answers: bool) -> Tuple[List[str], List[int]]:
    texts: List[str] = []
    indices: List[int] = []
    for i, q in enumerate(questions):
        text = preparar_texto_para_embedding(q, include_answer=include_answers)
        if text.strip():
            texts.append(text)
            indices.append(i)
    if not texts:
        raise RuntimeError("Não há textos válidos para gerar embeddings.")
    return texts, indices


def _build_cluster_label_prompt(samples: List[Dict[str, Any]]) -> str:
    formatted = []
    for i, q in enumerate(samples, start=1):
        formatted.append(f"Q{i}:\n{format_question_for_llm(q)}")
    joined = "\n\n".join(formatted)
    return (
        "Você é um especialista jurídico. Com base nessas questões, gere de 2 a 4 tags curtas e específicas "
        "que representem o conceito jurídico central em comum. Seja agnóstico à área (não cite a área). "
        "Exemplos: 'Dosimetria da Pena', 'Teoria do Crime', 'Ato Administrativo', 'Responsabilidade Civil'.\n\n"
        f"Questões:\n{joined}\n\n"
        "Responda apenas com uma lista JSON de strings, sem comentários nem texto adicional."
    )


def _label_clusters(client: OpenAIClient, clusters: Dict[int, List[int]], questions: List[Dict[str, Any]], sample_size: int) -> Dict[int, List[str]]:
    cluster_tags: Dict[int, List[str]] = {}
    for cid, idxs in clusters.items():
        if not idxs:
            cluster_tags[cid] = []
            continue
        sampled_idxs = random.sample(idxs, k=min(sample_size, len(idxs)))
        samples = [questions[i] for i in sampled_idxs]
        prompt = _build_cluster_label_prompt(samples)
        resp = client.get_chat_completion(prompt)
        tags: List[str] = []
        if resp:
            # Sanitizar blocos de código e extrair somente o array JSON
            cleaned = resp.strip()
            # Remover cercas de código ```json ... ```
            cleaned = cleaned.replace("```json", "").replace("```", "").strip()
            # Tentar localizar o primeiro '[' e o último ']'
            if '[' in cleaned and ']' in cleaned:
                cleaned = cleaned[cleaned.find('['): cleaned.rfind(']') + 1]
            try:
                tags = json.loads(cleaned)
                if not isinstance(tags, list):
                    tags = []
            except Exception:
                # fallback: dividir por vírgulas/linhas curtas
                tmp = cleaned.replace('[', '').replace(']', '')
                candidates = [t.strip().strip('"\'') for t in tmp.split(',')]
                tags = [t for t in candidates if 1 <= len(t) <= 60][:4]
        cluster_tags[cid] = tags
    return cluster_tags


def _choose_best_k(embeddings: np.ndarray, k_min: int = 2, k_max: int = 50, random_state: int = 42) -> int:
    """
    Seleciona automaticamente o melhor k com base no silhouette score.
    Limita k_max ao número de amostras - 1.
    Usa amostragem para cálculo do silhouette em datasets grandes.
    """
    n = len(embeddings)
    if n <= 2:
        return 1
    # Limita k ao número de pontos distintos para evitar avisos de convergência com pontos duplicados
    try:
        n_unique = np.unique(embeddings, axis=0).shape[0]
    except Exception:
        n_unique = n
    k_max = max(k_min, min(k_max, n - 1, max(1, n_unique - 1)))
    best_k = None
    best_score = -1.0
    # Amostra para cálculo do silhouette por performance
    sample_size = min(1000, n)
    with warnings.catch_warnings():
        warnings.simplefilter("ignore", ConvergenceWarning)
        for k in range(k_min, k_max + 1):
            try:
                km = KMeans(n_clusters=k, random_state=random_state, n_init='auto')
                labels = km.fit_predict(embeddings)
                # Todos pontos no mesmo cluster -> silhouette inválido
                if len(set(labels)) < 2:
                    continue
                score = silhouette_score(embeddings, labels, metric='euclidean', sample_size=sample_size, random_state=random_state)
                if score > best_score:
                    best_score = score
                    best_k = k
            except Exception:
                continue
    if best_k is None:
        # Fallback conservador
        return max(1, min(8, n - 1))
    return best_k

def _persist_clusters_to_db(questions: List[Dict[str, Any]]):
    """Persiste clusters na tabela TopicCluster (sem coluna Description).

    Name = tags concatenadas por ' | ' (ou 'Cluster <id>' se não houver tags).
    Atualiza Question.TopicClusterId e Question.VectorEmbedding.
    """
    conn = None
    try:
        conn = pyodbc.connect(get_connection_string())
        cursor = conn.cursor()

        # Descobrir colunas de TopicCluster dinamicamente
        try:
            cursor.execute("SELECT * FROM TopicCluster WHERE 1=0")
            topic_cols = {col[0] for col in cursor.description}  # type: ignore[attr-defined]
        except Exception as ex:  # noqa: BLE001
            logger.error("Não foi possível inspecionar TopicCluster: %s", ex)
            return
        has_area = "AreaDoDireitoId" in topic_cols

        # Mapear perguntas existentes: Statement -> Id
        question_map: Dict[str, Any] = {}
        cursor.execute("SELECT Id, Statement FROM Question")
        for row in cursor.fetchall():
            question_map[row.Statement] = row.Id

        default_area = 13  # só usado se coluna existir

        inserted = 0
        updated = 0

        for q in questions:
            cid = q.get("ClusterId")
            if cid is None:
                continue
            stmt = q.get("Statement")
            if not isinstance(stmt, str):
                continue
            qid = question_map.get(stmt)
            if not qid:
                continue
            tags = q.get("ClusterTags") or []
            if not isinstance(tags, list):
                tags = []
            name_val = " | ".join(tags) if tags else f"Cluster {cid}"

            # Upsert: primeiro verifica existência
            cursor.execute("SELECT 1 FROM TopicCluster WHERE Id = ?", cid)
            exists = cursor.fetchone() is not None
            if exists:
                if has_area:
                    cursor.execute(
                        "UPDATE TopicCluster SET Name = ?, AreaDoDireitoId = ? WHERE Id = ?",
                        name_val, default_area, cid
                    )
                else:
                    cursor.execute(
                        "UPDATE TopicCluster SET Name = ? WHERE Id = ?",
                        name_val, cid
                    )
                updated += 1
            else:
                if has_area:
                    cursor.execute(
                        "INSERT INTO TopicCluster (Id, Name, AreaDoDireitoId) VALUES (?, ?, ?)",
                        cid, name_val, default_area
                    )
                else:
                    cursor.execute(
                        "INSERT INTO TopicCluster (Id, Name) VALUES (?, ?)",
                        cid, name_val
                    )
                inserted += 1

            emb = q.get("Embedding")
            emb_bytes = np.array(emb).tobytes() if isinstance(emb, list) else None
            cursor.execute(
                "UPDATE Question SET TopicClusterId = ?, VectorEmbedding = ? WHERE Id = ?",
                cid, emb_bytes, qid
            )

        conn.commit()
        logger.info(
            "Clusters persistidos: inseridos=%s atualizados=%s (coluna AreaDoDireitoId=%s)",
            inserted, updated, has_area
        )
    except Exception as e:  # noqa: BLE001
        logger.error("Falha na persistência de clusters: %s", e, exc_info=True)
        if conn:
            conn.rollback()
    finally:
        if conn:
            conn.close()


def run_cluster_pipeline(
    output_dir: Path = OUTPUT_DIR,
    include_answers: bool = False,
    n_clusters: Optional[int] = None,
    sample_size: int = 4,
    overwrite: bool = False,
    persist_db: bool = False,
    auto_k: bool = False,
    k_min: int = 2,
    k_max: int = 50,
) -> Path:
    """
    - Lê todas as questões processadas em output/.
    - Gera embeddings e aplica K-Means no dataset completo (sem filtrar por AreaId).
    - Rotula cada cluster com tags agnósticas usando LLM.
    - Persiste ClusterId e ClusterTags no JSON final (output/clustered_questions.json).
    - TODO opcional: persistir em banco quando persist_db=True.
    """
    client = OpenAIClient()

    # 1) Carregar questões
    questions = _load_all_questions_from_output(output_dir)

    # 2) Preparar textos e embeddings
    texts, indices = _prepare_texts(questions, include_answers=include_answers)
    
    # Check if embeddings already exist in questions and are numpy arrays
    # If they exist and are numpy arrays, use them directly.
    # Otherwise, generate them.
    if questions and "Embedding" in questions[0] and isinstance(questions[0]["Embedding"], list):
        # Convert list of floats to numpy array
        embeddings = np.array([q["Embedding"] for q in questions if "Embedding" in q])
        logger.info("Usando embeddings existentes nas questões.")
    else:
        embeddings = client.generate_embeddings(texts)
        if embeddings is None:
            raise RuntimeError("Falha ao gerar embeddings para clusterização.")
        # Add embeddings to questions for later persistence
        for i, q_idx in enumerate(indices):
            questions[q_idx]["Embedding"] = embeddings[i].tolist() # Store as list for JSON

    # 3) K-Means no dataset completo
    # (clusterer não é mais necessário diretamente aqui; usamos KMeans abaixo)
    if auto_k or n_clusters is None:
        k = _choose_best_k(embeddings, k_min=k_min, k_max=k_max, random_state=CLUSTERING_CONFIG["random_state"])
        logger.info("k (auto) selecionado via silhouette: %s", k)
    else:
        k = n_clusters or CLUSTERING_CONFIG["n_clusters"]
        if len(embeddings) < k:
            k = max(1, len(embeddings))
    km = KMeans(n_clusters=k, random_state=CLUSTERING_CONFIG["random_state"], n_init='auto')
    labels = km.fit_predict(embeddings)

    # 4) Mapear cluster -> índices de questões
    clusters: Dict[int, List[int]] = {i: [] for i in range(int(labels.max()) + 1)}
    for i, idx in enumerate(indices):
        cid = int(labels[i])
        clusters[cid].append(idx)

    # 5) Rotular clusters com LLM (agnóstico)
    tags_map = _label_clusters(client, clusters, questions, sample_size=sample_size)

    # 6) Propagar ClusterId e ClusterTags para questões
    for cid, idxs in clusters.items():
        tags = tags_map.get(cid, [])
        for qi in idxs:
            questions[qi]["ClusterId"] = cid
            questions[qi]["ClusterTags"] = tags

    # 7) Persistir JSON agregado em output/
    out_file = output_dir / "clustered_questions.json"
    if out_file.exists() and not overwrite:
        suffix = random.randint(1000, 9999)
        out_file = output_dir / f"clustered_questions_{suffix}.json"
    save_json(questions, out_file)

    logger.info("Clusterização concluída. Arquivo salvo em: %s", out_file)

    # 8) Persistência no DB (opcional)
    if persist_db:
        logger.info("Iniciando persistência de clusters no banco de dados...")
        _persist_clusters_to_db(questions)

    return out_file