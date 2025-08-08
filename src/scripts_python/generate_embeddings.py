import logging
import pyodbc
import numpy as np
from tqdm import tqdm

from utils.config import get_connection_string
from utils.openai_client import OpenAIClient
from utils.text_processing import preparar_texto_para_embedding

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

def fetch_questions_without_embedding(cursor):
    """Busca questões que ainda não possuem um vetor de embedding."""
    logger.info("Buscando questões sem embedding no banco de dados...")
    query = "SELECT Id, Statement, AlternativeA, AlternativeB, AlternativeC, AlternativeD FROM Question WHERE VectorEmbedding IS NULL;"
    cursor.execute(query)
    columns = [column[0] for column in cursor.description]
    questions = [dict(zip(columns, row)) for row in cursor.fetchall()]
    logger.info(f"Encontradas {len(questions)} questões para gerar embeddings.")
    return questions

def run_embedding_generation():
    """Função principal que gera e salva os embeddings."""
    conn = None
    try:
        conn = pyodbc.connect(get_connection_string())
        cursor = conn.cursor()
        client = OpenAIClient()

        questions = fetch_questions_without_embedding(cursor)
        if not questions:
            logger.info("✅ Nenhuma questão nova para processar. Tudo atualizado.")
            return

        # Prepara os textos a serem enviados para a API da OpenAI
        texts_to_embed = [preparar_texto_para_embedding(q) for q in questions]
        
        # Gera os embeddings em lote usando o nosso cliente
        embeddings = client.generate_embeddings(texts_to_embed)
        
        if embeddings is None or len(embeddings) != len(questions):
            raise Exception("A geração de embeddings falhou ou retornou um número inesperado de vetores.")

        # Prepara os dados para a atualização em massa (muito mais rápido)
        update_data = []
        for i, question in enumerate(questions):
            embedding_vector = embeddings[i]
            # Converte o vetor numpy para o formato de bytes que o banco espera
            embedding_bytes = np.array(embedding_vector, dtype=np.float32).tobytes()
            update_data.append((embedding_bytes, question['Id']))

        logger.info(f"Atualizando {len(update_data)} questões no banco de dados com seus novos embeddings...")
        
        update_query = "UPDATE Question SET VectorEmbedding = ? WHERE Id = ?;"
        cursor.fast_executemany = True
        cursor.executemany(update_query, update_data)
        
        conn.commit()
        logger.info("🎉 Sucesso! Embeddings gerados e salvos no banco de dados.")

    except Exception as e:
        logger.error(f"❌ Ocorreu um erro crítico durante a geração de embeddings: {e}", exc_info=True)
        if conn:
            conn.rollback()
    finally:
        if conn:
            conn.close()
            logger.info("🔌 Conexão com o banco de dados fechada.")

if __name__ == "__main__":
    run_embedding_generation()