# pipeline_cluster.py (Versão com correção no INSERT do TopicCluster)

import logging
import pyodbc
import numpy as np
from sklearn.cluster import KMeans
from tqdm import tqdm

from utils.config import get_connection_string, AREAS_DIREITO
from utils.openai_client import OpenAIClient

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

# Constantes do Pipeline
MIN_CLUSTERS_TO_TEST = 2  # Ajustado para permitir datasets pequenos
MAX_CLUSTERS_TO_TEST = 60

def fetch_unprocessed_questions_by_area(cursor, area_id: int) -> list:
    """Busca questões de uma área que já têm embedding mas não têm cluster."""
    logger.info(f"Buscando questões não clusterizadas para a Área do Direito ID: {area_id}...")
    query = """
        SELECT q.Id, q.Statement, q.VectorEmbedding
        FROM Question q
        JOIN Subjects s ON q.SubjectsId = s.Id
        WHERE q.VectorEmbedding IS NOT NULL AND q.TopicClusterId IS NULL AND s.AreaDoDireito = ?;
    """
    try:
        cursor.execute(query, area_id)
        columns = [column[0] for column in cursor.description]
        questions = []
        for row in cursor.fetchall():
            question_dict = dict(zip(columns, row))
            question_dict['VectorEmbedding'] = np.frombuffer(row.VectorEmbedding, dtype=np.float32)
            questions.append(question_dict)
        logger.info(f"Encontradas {len(questions)} questões para clusterizar na área ID {area_id}.")
        return questions
    except Exception as e:
        logger.error(f"Erro ao buscar questões do banco para a área {area_id}: {e}")
        return []

def find_optimal_k(embeddings: np.ndarray, min_k: int, max_k: int) -> int:
    """Calcula o número ideal de clusters (k) usando o Método do Cotovelo."""
    num_samples = len(embeddings)
    if num_samples < 2:
        logger.warning(f"Apenas {num_samples} amostra(s). K ótimo será 1.")
        return 1
    
    # Garante que min_k e max_k sejam válidos
    effective_min_k = min(min_k, num_samples)
    effective_max_k = min(max_k, num_samples)
    if effective_min_k > effective_max_k: effective_min_k = effective_max_k
    
    k_range = range(effective_min_k, effective_max_k + 1)
    if not k_range: return 1

    inertias = []
    for k in tqdm(k_range, desc="Testando valores de k"):
        kmeans = KMeans(n_clusters=k, random_state=42, n_init='auto')
        kmeans.fit(embeddings)
        inertias.append(kmeans.inertia_)
        
    # Lógica de detecção de cotovelo...
    if len(inertias) <= 1: return k_range[0]
    deltas = np.diff(inertias, 1)
    delta_deltas = np.diff(deltas, 1)
    if len(delta_deltas) == 0: return k_range[0]
    
    optimal_k_index = np.argmax(delta_deltas) + 1
    optimal_k = k_range[optimal_k_index]
    logger.info(f"✅ Análise do Cotovelo concluída. K ótimo encontrado: {optimal_k}")
    return optimal_k

def generate_name_for_cluster(client: OpenAIClient, questions_in_cluster: list, area_name: str) -> str | None:
    sample_statements = [q['Statement'] for q in questions_in_cluster[:7]]
    formatted_statements = "\n- ".join(sample_statements)
    prompt = f"""
    Aja como um jurista especialista. As questões a seguir são da área de '{area_name}'.
    Crie um nome curto e específico (3 a 6 palavras) para o tópico central.
    Responda APENAS com o nome do tópico.
    Exemplos: {formatted_statements}
    """
    return client.generate_cluster_name(prompt)

def save_results_to_db(cursor, cluster_id: int, area_id: int, cluster_name: str, questions_in_cluster: list):
    """Salva os resultados de forma segura no banco de dados."""
    try:
        # Verifica se o cluster com este ID já existe
        cursor.execute("SELECT Id FROM TopicCluster WHERE Id = ?", cluster_id)
        row = cursor.fetchone()
        
        if not row:
            # --- CORREÇÃO PRINCIPAL ---
            # A query de inserção agora inclui o 'Id' do cluster.
            logger.info(f"Criando novo cluster: '{cluster_name}' com ID={cluster_id}.")
            desc = f"Tópico sobre '{cluster_name}'. Gerado por IA."
            insert_query = "INSERT INTO TopicCluster (Id, Name, Description, AreaDoDireitoId) VALUES (?, ?, ?, ?)"
            cursor.execute(insert_query, cluster_id, cluster_name, desc, area_id)
        
        question_ids_to_update = [q['Id'] for q in questions_in_cluster]
        update_data = [(cluster_id, q_id) for q_id in question_ids_to_update]
        
        logger.info(f"Atualizando {len(update_data)} questões para o cluster ID {cluster_id}...")
        update_query = "UPDATE Question SET TopicClusterId = ? WHERE Id = ?;"
        cursor.fast_executemany = True
        cursor.executemany(update_query, update_data)

    except Exception as e:
        logger.error(f"Erro ao salvar resultados para o cluster '{cluster_name}': {e}", exc_info=True)
        raise

def run_pipeline():
    """Função principal que orquestra todo o processo de clustering e nomeação."""
    conn = None
    try:
        conn = pyodbc.connect(get_connection_string())
        client = OpenAIClient()

        for area_id, area_name in AREAS_DIREITO.items():
            logger.info(f"--- INICIANDO PROCESSAMENTO PARA A ÁREA: {area_name.upper()} ---")
            cursor = conn.cursor()
            try:
                questions = fetch_unprocessed_questions_by_area(cursor, area_id)
                if not questions:
                    logger.info(f"Nenhuma questão para clusterizar em {area_name}.")
                    continue

                embedding_vectors = np.array([q['VectorEmbedding'] for q in questions])
                optimal_k = find_optimal_k(embedding_vectors, MIN_CLUSTERS_TO_TEST, MAX_CLUSTERS_TO_TEST)
                kmeans = KMeans(n_clusters=optimal_k, random_state=42, n_init='auto')
                cluster_labels = kmeans.fit_predict(embedding_vectors)
                
                grouped_clusters = {i: [] for i in range(optimal_k)}
                for i, question in enumerate(questions):
                    grouped_clusters[cluster_labels[i]].append(question)
                    
                for temp_label, questions_in_cluster in tqdm(grouped_clusters.items(), desc=f"Processando Clusters de {area_name}"):
                    if not questions_in_cluster: continue
                    
                    cluster_name = generate_name_for_cluster(client, questions_in_cluster, area_name)
                    if not cluster_name: continue
                    
                    # --- CORREÇÃO PRINCIPAL ---
                    # Passando o 'temp_label' (que é o ID do cluster) para a função de salvar.
                    final_cluster_id = int(temp_label)
                    save_results_to_db(cursor, final_cluster_id, area_id, cluster_name, questions_in_cluster)

                conn.commit()
                logger.info(f"--- PROCESSAMENTO PARA {area_name.upper()} CONCLUÍDO E SALVO ---")
            except Exception as area_error:
                conn.rollback()
        logger.info("🎉🎉🎉 Processo de clustering concluído para todas as áreas! 🎉🎉🎉")
    except Exception as e:
        if conn: conn.rollback()
    finally:
        if conn: conn.close()
        logger.info("🔌 Conexão com o banco de dados fechada.")

if __name__ == "__main__":
    run_pipeline()