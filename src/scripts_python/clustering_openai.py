import os
import logging
import pyodbc
import numpy as np
from openai import OpenAI
from sklearn.cluster import KMeans
from tqdm import tqdm
from dotenv import load_dotenv

# --- CONFIGURAÇÃO E IMPORTS ---

# Carregar variáveis de ambiente do arquivo .env
load_dotenv()

# Usando a estrutura de configuração do seu projeto
from utils.config import get_connection_string

# Configurar logging
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

# Configurações do modelo
OPENAI_API_KEY = os.getenv("OPENAI_API_KEY")
EMBEDDING_MODEL = "text-embedding-3-small"
NUM_CLUSTERS = 50  # Número desejado de clusters semânticos

# --- FUNÇÕES DE BANCO DE DADOS ---

def create_db_connection():
    """Cria e retorna uma conexão com o banco de dados usando a configuração do projeto."""
    try:
        connection_string = get_connection_string()
        conn = pyodbc.connect(connection_string)
        logger.info("✅ Conexão com o banco de dados estabelecida com sucesso!")
        return conn
    except Exception as e:
        logger.error(f"❌ Falha na conexão com o banco de dados: {e}")
        raise

def fetch_questions_from_db(cursor):
    """Busca questões do banco de dados que ainda não foram processadas."""
    logger.info("Buscando questões do banco de dados para processamento...")
    query = """
        SELECT Id, Statement, AlternativeA, AlternativeB, AlternativeC, AlternativeD
        FROM Question
        WHERE TopicClusterId IS NULL OR VectorEmbedding IS NULL;
    """
    cursor.execute(query)
    columns = [column[0] for column in cursor.description]
    questions = [dict(zip(columns, row)) for row in cursor.fetchall()]
    logger.info(f"Encontradas {len(questions)} questões para processar.")
    return questions

def save_results_to_db(cursor, results):
    """
    Salva os embeddings e IDs de cluster no banco de dados.
    Garante que os clusters existam antes de atualizar as questões.
    """
    # 1. Garantir que os clusters existam na tabela TopicCluster
    cluster_ids = {res['cluster_id'] for res in results}
    logger.info(f"Sincronizando {len(cluster_ids)} clusters na tabela TopicCluster...")
    
    cursor.execute("SELECT Id FROM TopicCluster")
    existing_cluster_ids = {row.Id for row in cursor.fetchall()}
    
    new_cluster_ids = cluster_ids - existing_cluster_ids
    if new_cluster_ids:
        logger.info(f"Inserindo {len(new_cluster_ids)} novos clusters...")
        cluster_insert_query = "INSERT INTO TopicCluster (Id, Name) VALUES (?, ?)"
        cluster_data_to_insert = [(cid, f'Cluster Semântico {cid}') for cid in new_cluster_ids]
        cursor.executemany(cluster_insert_query, cluster_data_to_insert)

    # 2. Atualizar cada questão com seu embedding e cluster_id
    logger.info(f"Atualizando {len(results)} questões no banco de dados...")
    update_query = "UPDATE Question SET VectorEmbedding = ?, TopicClusterId = ? WHERE Id = ?;"
    
    for result in tqdm(results, desc="Atualizando questões no BD"):
        question_id = result['question_id']
        embedding_vector = result['embedding']
        cluster_id = result['cluster_id']
        
        # Converte o vetor numpy para bytes (formato varbinary)
        embedding_bytes = np.array(embedding_vector, dtype=np.float32).tobytes()
        
        cursor.execute(update_query, embedding_bytes, cluster_id, question_id)

# --- FUNÇÕES DE PROCESSAMENTO DE IA (Mantidas do seu script original) ---

def create_openai_client():
    """Criar cliente OpenAI"""
    if not OPENAI_API_KEY:
        raise ValueError("OPENAI_API_KEY não encontrada no arquivo .env")
    return OpenAI(api_key=OPENAI_API_KEY)

def preparar_texto_para_embedding(dados_questao):
    """Preparar texto da questão para embedding SEM incluir a resposta correta"""
    enunciado = dados_questao.get('Statement', '')
    alt_a = dados_questao.get('AlternativeA', '')
    alt_b = dados_questao.get('AlternativeB', '')
    alt_c = dados_questao.get('AlternativeC', '')
    alt_d = dados_questao.get('AlternativeD', '')
    
    texto_completo = f"""Enunciado: {enunciado}
Alternativas: A) {alt_a} B) {alt_b} C) {alt_c} D) {alt_d}"""
    
    return texto_completo.strip()

def gerar_embeddings(client, questions_data):
    """Gerar embeddings para todas as questões."""
    embeddings = []
    processed_question_ids = []
    
    logger.info(f"Iniciando geração de embeddings para {len(questions_data)} questões...")
    
    for question in tqdm(questions_data, desc="Gerando embeddings"):
        try:
            texto = preparar_texto_para_embedding(question)
            if not texto:
                logger.warning(f"Texto vazio para questão {question['Id']}, pulando...")
                continue
            
            response = client.embeddings.create(model=EMBEDDING_MODEL, input=texto)
            embedding = response.data[0].embedding
            
            embeddings.append(embedding)
            processed_question_ids.append(question['Id'])
        except Exception as e:
            logger.error(f"Erro ao gerar embedding para questão {question['Id']}: {e}")
            continue
            
    logger.info(f"Geração de embeddings concluída. {len(embeddings)} vetores criados.")
    return np.array(embeddings), processed_question_ids

def aplicar_clustering(embeddings, n_clusters=NUM_CLUSTERS):
    """Aplicar K-Means clustering."""
    logger.info(f"Iniciando a clusterização de {len(embeddings)} questões em {n_clusters} clusters.")
    
    if len(embeddings) < n_clusters:
        n_clusters = max(1, len(embeddings))
        logger.warning(f"Número de clusters reduzido para {n_clusters} devido ao número limitado de questões")
    
    kmeans = KMeans(n_clusters=n_clusters, random_state=42, n_init='auto')
    cluster_labels = kmeans.fit_predict(embeddings)
    
    logger.info("Clusterização concluída.")
    return cluster_labels

# --- FUNÇÃO PRINCIPAL (Orquestrador) ---

def main():
    """Função principal que orquestra todo o processo."""
    conn = None
    try:
        # 1. Conectar ao Banco de Dados
        conn = create_db_connection()
        cursor = conn.cursor()

        # 2. Buscar as questões a serem processadas
        questions_to_process = fetch_questions_from_db(cursor)
        if not questions_to_process:
            logger.info("Nenhuma questão nova para processar. Encerrando.")
            return
        
        # 3. Gerar Embeddings
        client = create_openai_client()
        embeddings, processed_ids = gerar_embeddings(client, questions_to_process)
        if len(embeddings) == 0:
            logger.error("Nenhum embedding foi gerado. Abortando.")
            return
            
        # 4. Aplicar Clustering
        cluster_labels = aplicar_clustering(embeddings)

        # 5. Combinar os resultados
        results_to_save = []
        for i, question_id in enumerate(processed_ids):
            results_to_save.append({
                'question_id': question_id,
                'embedding': embeddings[i],
                'cluster_id': int(cluster_labels[i])
            })
        
        # 6. Salvar os resultados no banco de dados
        save_results_to_db(cursor, results_to_save)
        
        # 7. Efetivar a transação
        logger.info("Confirmando todas as alterações no banco de dados...")
        conn.commit()
        logger.info("🎉 Processo concluído e dados salvos com sucesso!")

    except Exception as e:
        logger.error(f"❌ Ocorreu um erro crítico no processo: {e}", exc_info=True)
        if conn:
            logger.warning("Revertendo todas as alterações no banco de dados devido ao erro.")
            conn.rollback()
    finally:
        if conn:
            conn.close()
            logger.info("🔌 Conexão com o banco de dados fechada.")

if __name__ == "__main__":
    main()
    