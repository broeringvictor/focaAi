"""
Módulo para gerar e salvar embeddings para as questões.
"""
import logging
from pathlib import Path
from time import sleep
from tqdm import tqdm

from utils.config import CLUSTERING_CONFIG, RATE_LIMIT_CONFIG
from utils.file_utils import load_all_questions, save_json
from utils.openai_client import OpenAIClient
from utils.text_processing import preparar_texto_para_embedding

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

class EmbeddingGenerator:
    """Gera e armazena embeddings para questões."""

    def __init__(self):
        self.openai_client = OpenAIClient()
        self.embedding_model = CLUSTERING_CONFIG["model"]
        logger.info("Usando o modelo de embedding: %s", self.embedding_model)

    def _generate_embeddings_batch(self, texts: list[str]) -> list[list[float]]:
        """Gera embeddings para um lote de textos."""
        try:
            # O cliente retorna um np.ndarray (n_samples x dim) ou None
            embeddings_nd = self.openai_client.generate_embeddings(
                textos=texts,
                model=self.embedding_model
            )
            if embeddings_nd is None:
                return [None] * len(texts)
            # Converte para lista de listas para serialização fácil em JSON
            return embeddings_nd.tolist()
        except Exception as e:
            logger.error("Erro ao gerar embeddings em lote: %s", e)
            # Retorna uma lista de Nones para manter o mapeamento com os textos originais
            return [None] * len(texts)

    def process_questions_in_batches(self, questoes_dir: Path, batch_size: int | None = None):
        """
        Processa todas as questões em um diretório, gerando embeddings em lotes.

        Args:
            questoes_dir: O diretório contendo os arquivos JSON das questões.
            batch_size: O número de questões a serem processadas em cada lote.
        """
        logger.info("Iniciando a geração de embeddings para questões em '%s'...", questoes_dir)
        # Usa o batch_size do config se não for fornecido
        if batch_size is None:
            batch_size = RATE_LIMIT_CONFIG.get("embedding_batch_size", 10)
        
        all_questions = load_all_questions(questoes_dir)
        if not all_questions:
            logger.warning("Nenhuma questão encontrada para processar.")
            return

        # Constrói lista de tarefas a processar (suporta arquivos com lista de questões e arquivos unitários)
        tasks: list[tuple[str, int | None, dict]] = []  # (file_name, index_in_list or None, question_dict)
        for fname, qdata in all_questions.items():
            if isinstance(qdata, list):
                for idx, item in enumerate(qdata):
                    if isinstance(item, dict) and "Embedding" not in item:
                        tasks.append((fname, idx, item))
            elif isinstance(qdata, dict):
                if "Embedding" not in qdata:
                    tasks.append((fname, None, qdata))

        if not tasks:
            logger.info("Todas as questões já possuem embeddings. Nenhuma ação necessária.")
            return

        logger.info(
            "Encontradas %d questões sem embedding em %d arquivo(s). Processando em lotes de %d...",
            len(tasks), len(all_questions), batch_size,
        )

        processed_count = 0
        error_count = 0

        modified_files: set[str] = set()

        with tqdm(total=len(tasks), desc="Gerando Embeddings") as pbar:
            for i in range(0, len(tasks), batch_size):
                batch_tasks = tasks[i:i + batch_size]

                # Dados do lote
                batch_files = [t[0] for t in batch_tasks]
                batch_data = [t[2] for t in batch_tasks]

                # Prepara os textos para o lote (formato pensado para embeddings)
                texts_to_embed = [
                    preparar_texto_para_embedding(q, include_answer=False) for q in batch_data
                ]

                # Gera embeddings para o lote
                embeddings = self._generate_embeddings_batch(texts_to_embed)
                
                # O cliente já respeita rate limit entre sub-lotes; pausa leve opcional
                sleep(0.1)

                # Processa os resultados do lote
                for idx, file_name in enumerate(batch_files):
                    embedding = embeddings[idx]
                    if embedding is not None:
                        question_data = batch_data[idx]
                        question_data["Embedding"] = embedding
                        modified_files.add(file_name)
                        processed_count += 1
                    else:
                        logger.error("Falha ao gerar embedding para item no arquivo '%s'.", file_name)
                        error_count += 1

                pbar.update(len(batch_tasks))

        # Persiste alterações por arquivo de origem
        save_errors = 0
        for fname in sorted(modified_files):
            file_path = questoes_dir / fname
            data_to_save = all_questions[fname]
            if not save_json(data_to_save, file_path, indent=4):
                logger.error("Erro ao salvar alterações no arquivo '%s'.", fname)
                save_errors += 1

        logger.info("%s", "="*60)
        logger.info("RELATÓRIO DE GERAÇÃO DE EMBEDDINGS")
        logger.info("%s", "="*60)
        logger.info("Total de questões que precisavam de embedding: %d", len(tasks))
        logger.info("Embeddings gerados com sucesso: %d", processed_count)
        logger.info("Erros de geração: %d", error_count)
        logger.info("Erros ao salvar: %d", save_errors)
        logger.info("%s", "="*60)

def run_embedding_generation(output_dir: str):
    """
    Função principal para ser chamada pelo CLI.
    """
    questoes_dir = Path(output_dir)
    if not questoes_dir.is_dir():
        logger.error("O diretório de saída '%s' não foi encontrado.", output_dir)
        return

    generator = EmbeddingGenerator()
    generator.process_questions_in_batches(questoes_dir)

