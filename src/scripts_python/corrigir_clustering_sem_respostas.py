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

def preparar_texto_sem_resposta(dados_questao):
    """Preparar texto da questão SEM incluir a resposta correta"""
    try:
        enunciado = dados_questao.get('Statement', '')
        alt_a = dados_questao.get('AlternativeA', '')
        alt_b = dados_questao.get('AlternativeB', '')
        alt_c = dados_questao.get('AlternativeC', '')
        alt_d = dados_questao.get('AlternativeD', '')
        
        # Texto SEM a resposta correta - isso é a CORREÇÃO principal
        texto_completo = f"""Enunciado: {enunciado}
Alternativas: A) {alt_a} B) {alt_b} C) {alt_c} D) {alt_d}"""
        
        return texto_completo.strip()
    except Exception as e:
        logger.error(f"Erro ao preparar texto para embedding: {e}")
        return ""

def carregar_dados_originais(json_dir='questoes_json'):
    """Carregar dados originais das questões"""
    if not os.path.exists(json_dir):
        raise FileNotFoundError(f"Diretório '{json_dir}' não encontrado.")
    
    questoes_dados = {}
    
    json_files = [f for f in os.listdir(json_dir) if f.endswith('.json')]
    logger.info(f"Carregando {len(json_files)} arquivos originais...")
    
    for arquivo in sorted(json_files):
        try:
            caminho_arquivo = os.path.join(json_dir, arquivo)
            
            with open(caminho_arquivo, 'r', encoding='utf-8') as f:
                dados = json.load(f)
            
            questoes_dados[arquivo] = dados
                
        except Exception as e:
            logger.error(f"Erro ao processar arquivo {arquivo}: {e}")
            continue
    
    logger.info(f"Carregadas {len(questoes_dados)} questões")
    return questoes_dados

def gerar_embeddings_corrigidos(client, questoes_dados):
    """Gerar embeddings corrigidos sem respostas corretas"""
    embeddings = []
    textos_corrigidos = []
    questoes_ids = []
    
    logger.info(f"Gerando embeddings corrigidos para {len(questoes_dados)} questões...")
    
    for i, (questao_id, dados) in enumerate(tqdm(questoes_dados.items(), desc="Gerando embeddings")):
        try:
            # Preparar texto SEM resposta correta
            texto_corrigido = preparar_texto_sem_resposta(dados)
            
            if not texto_corrigido.strip():
                logger.warning(f"Texto vazio para questão {questao_id}, pulando...")
                continue
                
            response = client.embeddings.create(
                model="text-embedding-3-small",
                input=texto_corrigido
            )
            
            embedding = response.data[0].embedding
            embeddings.append(embedding)
            textos_corrigidos.append(texto_corrigido)
            questoes_ids.append(questao_id)
            
            if (i + 1) % 10 == 0:
                logger.info(f"Processadas {i + 1}/{len(questoes_dados)} questões")
                
        except Exception as e:
            logger.error(f"Erro ao gerar embedding para questão {questao_id}: {e}")
            continue
    
    logger.info(f"Embeddings corrigidos gerados para {len(embeddings)} questões")
    return np.array(embeddings), textos_corrigidos, questoes_ids

def aplicar_clustering_corrigido(embeddings, n_clusters=50):
    """Aplicar K-Means clustering com embeddings corrigidos"""
    logger.info(f"Aplicando clustering corrigido para {len(embeddings)} questões em {n_clusters} clusters")
    
    if len(embeddings) < n_clusters:
        n_clusters = max(1, len(embeddings) // 2)
        logger.warning(f"Número de clusters reduzido para {n_clusters}")
    
    kmeans = KMeans(n_clusters=n_clusters, random_state=42, n_init=10)
    cluster_labels = kmeans.fit_predict(embeddings)
    
    logger.info("Clustering corrigido concluído")
    return cluster_labels

def salvar_resultados_corrigidos(questoes_dados, textos_corrigidos, questoes_ids, 
                                embeddings, cluster_labels, 
                                output_file='dados_clusterizados_corrigidos.json'):
    """Salvar resultados do clustering corrigido"""
    resultados = []
    
    for i, questao_id in enumerate(questoes_ids):
        dados_questao = questoes_dados[questao_id]
        
        resultado = {
            'id': questao_id,
            'texto_para_embedding': textos_corrigidos[i],  # Texto SEM resposta
            'dados_originais': dados_questao,
            'embedding': embeddings[i].tolist(),
            'cluster_id': int(cluster_labels[i])
        }
        
        resultados.append(resultado)
    
    # Salvar arquivo corrigido
    with open(output_file, 'w', encoding='utf-8') as f:
        json.dump(resultados, f, indent=2, ensure_ascii=False)
    
    logger.info(f"Resultados corrigidos salvos em '{output_file}'")
    
    # Gerar relatório comparativo
    gerar_relatorio_comparativo(resultados, cluster_labels)

def gerar_relatorio_comparativo(resultados, cluster_labels):
    """Gerar relatório do clustering corrigido"""
    from collections import Counter
    
    cluster_counts = Counter(cluster_labels)
    total_questoes = len(resultados)
    
    logger.info("\n" + "="*80)
    logger.info("RELATÓRIO DE CLUSTERING CORRIGIDO (SEM RESPOSTAS)")
    logger.info("="*80)
    logger.info(f"Total de questões clusterizadas: {total_questoes}")
    logger.info(f"Número de clusters gerados: {len(cluster_counts)}")
    logger.info("-"*80)
    
    # Mostrar distribuição por cluster
    for cluster_id in sorted(cluster_counts.keys()):
        count = cluster_counts[cluster_id]
        percentage = (count / total_questoes) * 100
        logger.info(f"Cluster {cluster_id:2d}: {count:3d} questões ({percentage:5.1f}%)")
    
    # Distribuição por área do direito
    logger.info("\n" + "-"*80)
    logger.info("DISTRIBUIÇÃO POR ÁREA DO DIREITO (CLUSTERING CORRIGIDO):")
    logger.info("-"*80)
    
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
    
    logger.info("="*80)

def comparar_clustering_original():
    """Comparar com clustering original se existir"""
    arquivo_original = 'dados_clusterizados_openai.json'
    if os.path.exists(arquivo_original):
        logger.info("\nComparando com clustering original...")
        
        with open(arquivo_original, 'r', encoding='utf-8') as f:
            dados_originais = json.load(f)
        
        clusters_originais = Counter([q['cluster_id'] for q in dados_originais])
        
        logger.info(f"Clustering original: {len(clusters_originais)} clusters para {len(dados_originais)} questões")
        logger.info("Agora compare com os resultados do clustering corrigido acima.")

def main():
    """Função principal"""
    try:
        # Carregar dados originais
        questoes_dados = carregar_dados_originais()
        
        # Criar cliente OpenAI
        client = create_openai_client()
        
        # Gerar embeddings corrigidos (sem respostas)
        embeddings, textos_corrigidos, questoes_ids = gerar_embeddings_corrigidos(client, questoes_dados)
        
        if len(embeddings) == 0:
            logger.error("Nenhum embedding foi gerado!")
            return
        
        # Aplicar clustering corrigido
        cluster_labels = aplicar_clustering_corrigido(embeddings)
        
        # Salvar resultados corrigidos
        salvar_resultados_corrigidos(questoes_dados, textos_corrigidos, questoes_ids, 
                                   embeddings, cluster_labels)
        
        logger.info("\n🎯 CLUSTERING CORRIGIDO CONCLUÍDO!")
        logger.info("Agora as questões são agrupadas apenas por conteúdo/tema,")
        logger.info("não pela resposta correta.")
        
    except Exception as e:
        logger.error(f"Erro na execução: {e}")
        raise

if __name__ == "__main__":
    main()
