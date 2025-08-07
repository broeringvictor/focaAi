import json
import os
import random
from collections import defaultdict
from time import sleep
from dotenv import load_dotenv

# Carrega as variáveis de ambiente
load_dotenv()

# LangChain Imports
from langchain_core.prompts import ChatPromptTemplate
from langchain_core.output_parsers import JsonOutputParser
from pydantic import BaseModel, Field
from langchain_openai import ChatOpenAI

# --- 1. Definição da Estrutura de Saída ---
class ClusterTags(BaseModel):
    cluster_id: int = Field(description="ID do cluster analisado")
    tags_principais: list[str] = Field(description="Lista de 3-5 tags principais que caracterizam o cluster")
    descricao_cluster: str = Field(description="Descrição breve do que caracteriza as questões deste cluster")
    areas_direito_presentes: list[str] = Field(description="Áreas do direito mais frequentes no cluster")

def create_langchain_chain():
    """Cria e retorna a cadeia LangChain para geração de tags."""
    
    # --- 2. Criação do Parser de Saída ---
    parser = JsonOutputParser(pydantic_object=ClusterTags)

    # --- 3. Criação do Prompt ---
    system_prompt = """Você é um especialista em Direito e análise de dados educacionais.

Sua tarefa é analisar um conjunto de questões de um mesmo cluster e gerar tags que caracterizem o tema comum entre elas.

**Instruções:**
1. Analise cuidadosamente as questões fornecidas do cluster
2. Identifique os temas, conceitos e áreas do direito em comum
3. Gere 3-5 tags principais que melhor caracterizem o cluster
4. Forneça uma descrição concisa do que caracteriza as questões
5. Liste as áreas do direito mais frequentes

**Critérios para as tags:**
- Devem ser específicas e descritivas
- Usar terminologia jurídica adequada
- Focar nos conceitos centrais, não apenas na área do direito
- Priorizar aspectos que diferenciem este cluster de outros

**Áreas do Direito de Referência:**
1: DIREITO_ADMINISTRATIVO, 2: DIREITO_AMBIENTAL, 3: DIREITO_CIVIL, 4: DIREITO_CONSTITUCIONAL,
5: DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE, 6: DIREITO_DO_CONSUMIDOR, 7: DIREITO_DO_TRABALHO,
8: DIREITO_EMPRESARIAL, 9: DIREITO_INTERNACIONAL, 10: DIREITO_TRIBUTARIO, 11: DIREITO_PENAL,
12: DIREITOS_HUMANOS, 13: ETICA, 14: FILOSOFIA_DO_DIREITO, 15: PROCESSO_CIVIL,
16: PROCESSO_DO_TRABALHO, 17: PROCESSO_PENAL, 18: DIREITO_FINANCEIRO, 19: DIREITO_ELEITORAL,
20: DIREITO_PREVIDENCIARIO

{format_instructions}
"""
    
    prompt = ChatPromptTemplate.from_messages([
        ("system", system_prompt),
        ("human", "Cluster ID: {cluster_id}\n\nQuestões do cluster:\n{questions_text}")
    ])
    
    prompt = prompt.partial(format_instructions=parser.get_format_instructions())

    # --- 4. Inicialização do Modelo de IA ---
    api_key = os.getenv("OPENAI_API_KEY")
    if not api_key:
        raise ValueError("OPENAI_API_KEY não encontrada no arquivo .env")
    
    model = ChatOpenAI(
        model="gpt-4",  # Usando GPT-4 para melhor qualidade na análise
        temperature=0.3,  # Pouca criatividade, mais precisão
        openai_api_key=api_key
    )

    # --- 5. Criação da Cadeia (Chain) ---
    chain = prompt | model | parser
    return chain

def carregar_dados_clusterizados(json_file='dados_clusterizados_corrigidos.json'):
    """Carrega os dados do arquivo de clustering CORRIGIDO (sem respostas)."""
    if not os.path.exists(json_file):
        # Fallback para o arquivo original se o corrigido não existir
        json_file_original = 'dados_clusterizados_openai.json'
        if os.path.exists(json_file_original):
            print(f"⚠️  Usando arquivo original '{json_file_original}' - recomenda-se executar primeiro corrigir_clustering_sem_respostas.py")
            json_file = json_file_original
        else:
            raise FileNotFoundError(f"Nenhum arquivo de clustering encontrado. Execute primeiro o clustering.")
    
    with open(json_file, 'r', encoding='utf-8') as f:
        dados = json.load(f)
    
    print(f"Carregados {len(dados)} questões clusterizadas de '{json_file}'")
    return dados

def agrupar_por_cluster(dados_clusterizados):
    """Agrupa as questões por cluster_id."""
    clusters = defaultdict(list)
    
    for questao in dados_clusterizados:
        cluster_id = questao.get('cluster_id')
        if cluster_id is not None:
            clusters[cluster_id].append(questao)
    
    print(f"Encontrados {len(clusters)} clusters únicos")
    return clusters

def selecionar_amostras_cluster(questoes_cluster, max_amostras=5):
    """Seleciona uma amostra representativa de questões do cluster."""
    if len(questoes_cluster) <= max_amostras:
        return questoes_cluster
    
    # Seleciona aleatoriamente, mas de forma determinística
    random.seed(42)  # Para reprodutibilidade
    return random.sample(questoes_cluster, max_amostras)

def formatar_questoes_para_prompt(questoes_amostra):
    """Formata as questões selecionadas para o prompt."""
    texto_questoes = []
    
    for i, questao in enumerate(questoes_amostra, 1):
        dados_originais = questao.get('dados_originais', {})
        area_direito = dados_originais.get('AreaDoDireito', 'N/A')
        
        # Mapear número para nome da área
        areas_map = {
            1: "DIREITO_ADMINISTRATIVO", 2: "DIREITO_AMBIENTAL", 3: "DIREITO_CIVIL",
            4: "DIREITO_CONSTITUCIONAL", 5: "DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE",
            6: "DIREITO_DO_CONSUMIDOR", 7: "DIREITO_DO_TRABALHO", 8: "DIREITO_EMPRESARIAL",
            9: "DIREITO_INTERNACIONAL", 10: "DIREITO_TRIBUTARIO", 11: "DIREITO_PENAL",
            12: "DIREITOS_HUMANOS", 13: "ETICA", 14: "FILOSOFIA_DO_DIREITO",
            15: "PROCESSO_CIVIL", 16: "PROCESSO_DO_TRABALHO", 17: "PROCESSO_PENAL",
            18: "DIREITO_FINANCEIRO", 19: "DIREITO_ELEITORAL", 20: "DIREITO_PREVIDENCIARIO"
        }
        
        area_nome = areas_map.get(area_direito, f"AREA_{area_direito}")
        
        questao_formatada = f"""
=== QUESTÃO {i} ===
ID: {questao.get('id', 'N/A')}
Área do Direito: {area_nome}

Texto da questão:
{questao.get('texto_para_embedding', 'N/A')}
"""
        texto_questoes.append(questao_formatada)
    
    return "\n".join(texto_questoes)

def gerar_tags_para_clusters(dados_clusterizados, output_file='tags_clusters.json'):
    """Função principal para gerar tags para todos os clusters."""
    
    print("Iniciando processo de geração de tags por cluster...")
    
    # Criar a cadeia LangChain
    chain = create_langchain_chain()
    
    # Agrupar questões por cluster
    clusters = agrupar_por_cluster(dados_clusterizados)
    
    # Ordenar clusters por ID para processamento consistente
    cluster_ids_ordenados = sorted(clusters.keys())
    
    resultados_tags = []
    
    print(f"\nProcessando {len(cluster_ids_ordenados)} clusters...")
    
    for cluster_id in cluster_ids_ordenados:
        questoes_cluster = clusters[cluster_id]
        print(f"\n[Cluster {cluster_id}] Processando cluster com {len(questoes_cluster)} questões...")
        
        try:
            # Selecionar amostra de questões
            amostras = selecionar_amostras_cluster(questoes_cluster, max_amostras=5)
            print(f"[Cluster {cluster_id}] Selecionadas {len(amostras)} questões para análise")
            
            # Formatar questões para o prompt
            questoes_formatadas = formatar_questoes_para_prompt(amostras)
            
            # Gerar tags usando LLM
            print(f"[Cluster {cluster_id}] Enviando para análise do LLM...")
            resultado = chain.invoke({
                "cluster_id": cluster_id,
                "questions_text": questoes_formatadas
            })
            
            # Adicionar informações extras ao resultado
            resultado_completo = {
                **resultado,
                "total_questoes_cluster": len(questoes_cluster),
                "questoes_analisadas": len(amostras),
                "amostras_ids": [q.get('id', 'N/A') for q in amostras]
            }
            
            resultados_tags.append(resultado_completo)
            
            print(f"[Cluster {cluster_id}] ✓ Tags geradas: {resultado['tags_principais']}")
            
            # Pausa para evitar rate limiting
            sleep(2)
            
        except Exception as e:
            print(f"[Cluster {cluster_id}] ✗ Erro ao gerar tags: {e}")
            # Adicionar registro de erro
            resultados_tags.append({
                "cluster_id": cluster_id,
                "erro": str(e),
                "total_questoes_cluster": len(questoes_cluster)
            })
            sleep(5)  # Pausa maior em caso de erro
            continue
    
    # Salvar resultados
    with open(output_file, 'w', encoding='utf-8') as f:
        json.dump(resultados_tags, f, indent=2, ensure_ascii=False)
    
    print(f"\n✓ Processo concluído! Tags salvas em '{output_file}'")
    
    # Gerar relatório
    gerar_relatorio_tags(resultados_tags)
    
    return resultados_tags

def gerar_relatorio_tags(resultados_tags):
    """Gera um relatório resumido das tags geradas."""
    
    print("\n" + "="*80)
    print("RELATÓRIO DE TAGS GERADAS POR CLUSTER")
    print("="*80)
    
    clusters_com_sucesso = [r for r in resultados_tags if 'tags_principais' in r]
    clusters_com_erro = [r for r in resultados_tags if 'erro' in r]
    
    print(f"Total de clusters processados: {len(resultados_tags)}")
    print(f"Clusters com tags geradas: {len(clusters_com_sucesso)}")
    print(f"Clusters com erro: {len(clusters_com_erro)}")
    
    if clusters_com_erro:
        print("\nClusters com erro:")
        for cluster in clusters_com_erro:
            print(f"  - Cluster {cluster['cluster_id']}: {cluster['erro']}")
    
    print("\n" + "-"*80)
    print("RESUMO DAS TAGS POR CLUSTER:")
    print("-"*80)
    
    for resultado in clusters_com_sucesso:
        cluster_id = resultado['cluster_id']
        tags = resultado['tags_principais']
        descricao = resultado['descricao_cluster']
        total_questoes = resultado['total_questoes_cluster']
        
        print(f"\nCluster {cluster_id} ({total_questoes} questões):")
        print(f"  Tags: {', '.join(tags)}")
        print(f"  Descrição: {descricao[:100]}...")
    
    print("\n" + "="*80)

def main():
    """Função principal."""
    try:
        # Carregar dados clusterizados
        dados = carregar_dados_clusterizados()
        
        # Gerar tags para clusters
        resultados = gerar_tags_para_clusters(dados)
        
        print(f"\nProcesso finalizado com sucesso!")
        
    except Exception as e:
        print(f"Erro na execução principal: {e}")
        raise

if __name__ == "__main__":
    main()
