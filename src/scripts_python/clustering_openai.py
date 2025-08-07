import json
import os
import logging
from openai import OpenAI
import numpy as np
from sklearn.cluster import KMeans
from tqdm import tqdm
from dotenv import load_dotenv

# Configurar logging
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

# Carregar variáveis de ambiente
load_dotenv()

def create_openai_client():
    """Criar cliente OpenAI"""
    api_key = os.getenv("OPENAI_API_KEY")
    if not api_key:
        raise ValueError("OPENAI_API_KEY não encontrada no arquivo .env")
    return OpenAI(api_key=api_key)

def preparar_texto_para_embedding(dados_questao):
    """Preparar texto da questão para embedding SEM incluir a resposta correta"""
    try:
        enunciado = dados_questao.get('Statement', '')
        alt_a = dados_questao.get('AlternativeA', '')
        alt_b = dados_questao.get('AlternativeB', '')
        alt_c = dados_questao.get('AlternativeC', '')
        alt_d = dados_questao.get('AlternativeD', '')
        
        # CORREÇÃO: Removemos a resposta correta do texto para embedding
        # Isso evita que questões sejam agrupadas por terem a mesma resposta
        texto_completo = f"""Enunciado: {enunciado}
Alternativas: A) {alt_a} B) {alt_b} C) {alt_c} D) {alt_d}"""
        
        return texto_completo.strip()
    except Exception as e:
        logger.error(f"Erro ao preparar texto para embedding: {e}")
        return ""

def gerar_embeddings(client, textos_questoes, questoes_ids):
    """Gerar embeddings para todas as questões"""
    embeddings = []
    dados_processados = []
    
    logger.info(f"Iniciando geração de embeddings para {len(textos_questoes)} questões...")
    
    for i, (questao_id, texto) in enumerate(tqdm(zip(questoes_ids, textos_questoes), 
                                                  desc="Gerando embeddings")):
        try:
            if not texto.strip():
                logger.warning(f"Texto vazio para questão {questao_id}, pulando...")
                continue
                
            response = client.embeddings.create(
                model="text-embedding-3-small",
                input=texto
            )
            
            embedding = response.data[0].embedding
            embeddings.append(embedding)
            dados_processados.append(questao_id)
            
            if (i + 1) % 10 == 0:
                logger.info(f"Processadas {i + 1}/{len(textos_questoes)} questões")
                
        except Exception as e:
            logger.error(f"Erro ao gerar embedding para questão {questao_id}: {e}")
            continue
    
    logger.info(f"Geração de embeddings concluída. {len(embeddings)} questões processadas com sucesso.")
    return np.array(embeddings), dados_processados

def aplicar_clustering(embeddings, n_clusters=50):
    """Aplicar K-Means clustering"""
    logger.info(f"Iniciando a clusterização de {len(embeddings)} questões em {n_clusters} clusters.")
    
    if len(embeddings) < n_clusters:
        n_clusters = max(1, len(embeddings) // 2)
        logger.warning(f"Número de clusters reduzido para {n_clusters} devido ao número limitado de questões")
    
    kmeans = KMeans(n_clusters=n_clusters, random_state=42, n_init=10)
    cluster_labels = kmeans.fit_predict(embeddings)
    
    logger.info("Clusterização concluída.")
    return cluster_labels

def carregar_dados_questoes(json_dir='questoes_json'):
    """Carregar dados de todas as questões"""
    if not os.path.exists(json_dir):
        raise FileNotFoundError(f"Diretório '{json_dir}' não encontrado.")
    
    questoes_dados = {}
    textos_questoes = []
    questoes_ids = []
    
    json_files = [f for f in os.listdir(json_dir) if f.endswith('.json')]
    logger.info(f"Encontrados {len(json_files)} arquivos JSON no diretório '{json_dir}'")
    
    for arquivo in sorted(json_files):
        try:
            caminho_arquivo = os.path.join(json_dir, arquivo)
            
            with open(caminho_arquivo, 'r', encoding='utf-8') as f:
                dados = json.load(f)
            
            texto_embedding = preparar_texto_para_embedding(dados)
            
            if texto_embedding.strip():  # Só adicionar se o texto não estiver vazio
                questoes_dados[arquivo] = dados
                textos_questoes.append(texto_embedding)
                questoes_ids.append(arquivo)
            else:
                logger.warning(f"Texto vazio para {arquivo}, arquivo ignorado")
                
        except Exception as e:
            logger.error(f"Erro ao processar arquivo {arquivo}: {e}")
            continue
    
    logger.info(f"Carregadas {len(questoes_dados)} questões válidas")
    return questoes_dados, textos_questoes, questoes_ids

def salvar_resultados(questoes_dados, textos_questoes, questoes_ids, embeddings, cluster_labels, 
                     output_file='dados_clusterizados_openai.json'):
    """Salvar resultados da clusterização"""
    resultados = []
    
    for i, questao_id in enumerate(questoes_ids):
        dados_questao = questoes_dados[questao_id]
        
        resultado = {
            'id': questao_id,
            'texto_para_embedding': textos_questoes[i],
            'dados_originais': dados_questao,
            'embedding': embeddings[i].tolist(),
            'cluster_id': int(cluster_labels[i])
        }
        
        resultados.append(resultado)
    
    # Salvar arquivo
    with open(output_file, 'w', encoding='utf-8') as f:
        json.dump(resultados, f, indent=2, ensure_ascii=False)
    
    logger.info(f"Resultados salvos com sucesso em '{output_file}'.")
    
    # Gerar relatório de clusters
    gerar_relatorio_clusters(resultados, cluster_labels)

def gerar_relatorio_clusters(resultados, cluster_labels):
    """Gerar relatório da distribuição dos clusters"""
    from collections import Counter
    
    cluster_counts = Counter(cluster_labels)
    total_questoes = len(resultados)
    
    logger.info("\n" + "="*60)
    logger.info("RELATÓRIO DE CLUSTERING")
    logger.info("="*60)
    logger.info(f"Total de questões clusterizadas: {total_questoes}")
    logger.info(f"Número de clusters gerados: {len(cluster_counts)}")
    logger.info("-"*60)
    
    # Mostrar distribuição por cluster
    for cluster_id in sorted(cluster_counts.keys()):
        count = cluster_counts[cluster_id]
        percentage = (count / total_questoes) * 100
        logger.info(f"Cluster {cluster_id:2d}: {count:3d} questões ({percentage:5.1f}%)")
    
    # Identificar clusters por área do direito se disponível
    logger.info("\n" + "-"*60)
    logger.info("DISTRIBUIÇÃO POR ÁREA DO DIREITO NOS CLUSTERS:")
    logger.info("-"*60)
    
    cluster_areas = {}
    for resultado in resultados:
        cluster_id = resultado['cluster_id']
        area = resultado['dados_originais'].get('AreaDoDireito', 'Não classificado')
        
        if cluster_id not in cluster_areas:
            cluster_areas[cluster_id] = Counter()
        cluster_areas[cluster_id][area] += 1
    
    for cluster_id in sorted(cluster_areas.keys()):
        areas = cluster_areas[cluster_id]
        logger.info(f"Cluster {cluster_id}: {dict(areas)}")
    
    logger.info("="*60)

def main():
    """Função principal"""
    try:
        # Carregar dados das questões
        questoes_dados, textos_questoes, questoes_ids = carregar_dados_questoes()
        
        if not questoes_dados:
            logger.error("Nenhuma questão válida encontrada!")
            return
        
        # Criar cliente OpenAI
        client = create_openai_client()
        
        # Gerar embeddings
        embeddings, questoes_processadas = gerar_embeddings(client, textos_questoes, questoes_ids)
        
        if len(embeddings) == 0:
            logger.error("Nenhum embedding foi gerado com sucesso!")
            return
        
        # Atualizar dados para apenas questões processadas com sucesso
        questoes_dados_filtrados = {qid: questoes_dados[qid] for qid in questoes_processadas}
        textos_filtrados = [textos_questoes[questoes_ids.index(qid)] for qid in questoes_processadas]
        
        # Aplicar clustering
        cluster_labels = aplicar_clustering(embeddings)
        
        # Salvar resultados
        salvar_resultados(questoes_dados_filtrados, textos_filtrados, questoes_processadas, 
                         embeddings, cluster_labels)
        
    except Exception as e:
        logger.error(f"Erro na execução principal: {e}")
        raise

if __name__ == "__main__":
    main()
        raise

if __name__ == "__main__":
    main()
