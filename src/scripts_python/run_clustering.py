"""
Orquestrador para o processo de clustering de questões.
Lê embeddings existentes do banco, clusteriza, nomeia os clusters com IA
e atualiza o banco de dados com os resultados.
"""

import logging
import pyodbc
import numpy as np
from collections import Counter
from tqdm import tqdm
from sklearn.cluster import KMeans

# Imports da sua estrutura de projeto
from utils.config import get_connection_string, CLUSTERING_CONFIG, AREAS_DIREITO
from utils.openai_client import OpenAIClient

# Configuração do logging
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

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


def fetch_data_for_clustering(cursor):
    """Busca questões que têm embedding mas ainda não têm cluster."""
    logger.info("Buscando questões e embeddings do banco de dados...")
    query = """
        SELECT q.Id, q.VectorEmbedding, q.Statement, s.AreaDoDireito
        FROM Question q
        JOIN Subjects s ON q.SubjectsId = s.Id
        WHERE q.VectorEmbedding IS NOT NULL AND q.TopicClusterId IS NULL;
    """
    cursor.execute(query)
    
    questions = []
    for row in cursor.fetchall():
        try:
            # Converte o varbinary de volta para um vetor numpy
            embedding = np.frombuffer(row.VectorEmbedding, dtype=np.float32)
            questions.append({
                'id': row.Id,
                'statement': row.Statement,
                'embedding': embedding,
                'area_id': row.AreaDoDireito
            })
        except Exception as e:
            logger.error(f"Erro ao processar embedding para a questão {row.Id}: {e}")
    
    logger.info(f"Encontradas {len(questions)} questões com embeddings para clusterizar.")
    return questions


def get_or_create_named_cluster(cursor, client, questions_in_cluster):
    """Gera um nome para um cluster e o salva no BD, retornando o ID final."""
    # Pega uma amostra de até 7 enunciados
    amostra_enunciados = [q['statement'] for q in questions_in_cluster[:7]]
    
    # Encontra a área do direito mais comum no cluster
    areas = [q['area_id'] for q in questions_in_cluster]
    area_id_comum = Counter(areas).most_common(1)[0][0]
    nome_area_comum = AREAS_DIREITO.get(area_id_comum, "Direito Geral")

    # Monta o prompt
    textos_formatados = "\n- ".join(amostra_enunciados)
    prompt = f"""
    Aja como um especialista em Direito. As seguintes questões pertencem predominantemente à área de '{nome_area_comum}'.
    Com base nos exemplos abaixo, crie um nome curto e conciso (3 a 5 palavras) para o tópico principal deste grupo.

    Exemplos de enunciados:
    - {textos_formatados}

    Responda APENAS com o nome do tópico. Exemplo: Recursos no Processo do Trabalho
    """
    
    cluster_name = client.generate_cluster_name(prompt)
    if not cluster_name:
        return None # Falha ao gerar nome

    # Verifica se o cluster com este NOME já existe
    cursor.execute("SELECT Id FROM TopicCluster WHERE Name = ?", cluster_name)
    row = cursor.fetchone()
    
    if row:
        logger.info(f"Cluster '{cluster_name}' já existe com Id={row.Id}. Reutilizando.")
        return row.Id
    else:
        logger.info(f"Criando novo cluster: '{cluster_name}'")
        insert_query = "INSERT INTO TopicCluster (Name, Description) OUTPUT INSERTED.Id VALUES (?, ?)"
        cursor.execute(insert_query, cluster_name, "Descrição gerada por IA.")
        new_id = cursor.fetchone()[0]
        return new_id


def update_questions_with_cluster_id(cursor, questions_to_update):
    """Atualiza a tabela Question com o TopicClusterId final."""
    logger.info(f"Atualizando {len(questions_to_update)} questões no banco...")
    update_query = "UPDATE Question SET TopicClusterId = ? WHERE Id = ?;"
    
    data_to_update = [(q['final_cluster_id'], q['id']) for q in questions_to_update]
    
    cursor.fast_executemany = True
    cursor.executemany(update_query, data_to_update)
    logger.info("Atualização das questões concluída.")


def run():
    """Função principal que orquestra todo o processo de clustering."""
    conn = None
    try:
        conn = create_db_connection()
        cursor = conn.cursor()
        client = OpenAIClient()

        # 1. Buscar dados do banco
        questions = fetch_data_for_clustering(cursor)
        if not questions:
            return

        # 2. Aplicar Clustering usando embeddings existentes
        embeddings = np.array([q['embedding'] for q in questions])
        n_clusters = CLUSTERING_CONFIG.get("n_clusters", 50)

        if len(embeddings) < n_clusters:
            n_clusters = max(1, len(embeddings))
            logger.warning(f"Número de clusters ajustado para {n_clusters} por insuficiência de dados.")

        kmeans = KMeans(n_clusters=n_clusters, random_state=42, n_init='auto')
        temp_cluster_labels = kmeans.fit_predict(embeddings)

        for i, question in enumerate(questions):
            question['temp_cluster_id'] = temp_cluster_labels[i]

        # 3. Nomear clusters e obter IDs finais do banco
        final_cluster_id_map = {}
        unique_temp_ids = sorted(list(set(temp_cluster_labels)))
        
        for temp_id in tqdm(unique_temp_ids, desc="Nomeando e Sincronizando Clusters"):
            questions_in_cluster = [q for q in questions if q['temp_cluster_id'] == temp_id]
            final_id = get_or_create_named_cluster(cursor, client, questions_in_cluster)
            if final_id:
                final_cluster_id_map[temp_id] = final_id
        
        # 4. Associar o ID final a cada questão e atualizar o banco
        questions_to_update = []
        for question in questions:
            temp_id = question['temp_cluster_id']
            final_id = final_cluster_id_map.get(temp_id)
            if final_id:
                question['final_cluster_id'] = final_id
                questions_to_update.append(question)
        
        if questions_to_update:
            update_questions_with_cluster_id(cursor, questions_to_update)
            conn.commit()
            logger.info("🎉 Processo concluído e dados salvos com sucesso!")
        else:
            logger.warning("Nenhum cluster pôde ser nomeado e salvo.")

    except Exception as e:
        logger.error(f"❌ Ocorreu um erro crítico: {e}", exc_info=True)
        if conn:
            conn.rollback()
    finally:
        if conn:
            conn.close()
            logger.info("🔌 Conexão com o banco de dados fechada.")

if __name__ == "__main__":
    run()