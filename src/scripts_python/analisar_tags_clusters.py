import json
import os
from collections import Counter, defaultdict

def carregar_tags_clusters(arquivo='tags_clusters.json'):
    """Carrega as tags geradas para os clusters."""
    if not os.path.exists(arquivo):
        raise FileNotFoundError(f"Arquivo '{arquivo}' não encontrado. Execute primeiro gerar_tags_clusters.py")
    
    with open(arquivo, 'r', encoding='utf-8') as f:
        tags_data = json.load(f)
    
    print(f"Carregadas tags de {len(tags_data)} clusters")
    return tags_data

def analisar_distribuicao_tags(tags_data):
    """Analisa a distribuição e frequência das tags."""
    
    print("\n" + "="*60)
    print("ANÁLISE DE DISTRIBUIÇÃO DAS TAGS")
    print("="*60)
    
    # Coletar todas as tags
    todas_tags = []
    clusters_validos = [c for c in tags_data if 'tags_principais' in c]
    
    for cluster in clusters_validos:
        todas_tags.extend(cluster['tags_principais'])
    
    # Contar frequência das tags
    contador_tags = Counter(todas_tags)
    
    print(f"Total de tags únicas: {len(contador_tags)}")
    print(f"Total de tags (com repetições): {len(todas_tags)}")
    print(f"Média de tags por cluster: {len(todas_tags) / len(clusters_validos):.1f}")
    
    print("\nTags mais frequentes:")
    for tag, freq in contador_tags.most_common(10):
        print(f"  {tag}: {freq} clusters")
    
    return contador_tags

def analisar_areas_direito(tags_data):
    """Analisa a distribuição por áreas do direito."""
    
    print("\n" + "="*60)
    print("ANÁLISE POR ÁREAS DO DIREITO")
    print("="*60)
    
    areas_counter = Counter()
    clusters_validos = [c for c in tags_data if 'areas_direito_presentes' in c]
    
    for cluster in clusters_validos:
        areas = cluster.get('areas_direito_presentes', [])
        areas_counter.update(areas)
    
    print("Áreas do direito mais frequentes nos clusters:")
    for area, freq in areas_counter.most_common():
        print(f"  {area}: {freq} clusters")
    
    return areas_counter

def gerar_relatorio_detalhado(tags_data, output_file='relatorio_tags_detalhado.txt'):
    """Gera um relatório detalhado das tags por cluster."""
    
    clusters_validos = [c for c in tags_data if 'tags_principais' in c]
    clusters_validos.sort(key=lambda x: x['cluster_id'])
    
    with open(output_file, 'w', encoding='utf-8') as f:
        f.write("RELATÓRIO DETALHADO DE TAGS POR CLUSTER\n")
        f.write("="*60 + "\n\n")
        
        for cluster in clusters_validos:
            cluster_id = cluster['cluster_id']
            tags = cluster['tags_principais']
            descricao = cluster['descricao_cluster']
            areas = cluster.get('areas_direito_presentes', [])
            total_questoes = cluster.get('total_questoes_cluster', 0)
            
            f.write(f"CLUSTER {cluster_id}\n")
            f.write("-" * 20 + "\n")
            f.write(f"Total de questões: {total_questoes}\n")
            f.write(f"Tags principais: {', '.join(tags)}\n")
            f.write(f"Áreas do direito: {', '.join(areas)}\n")
            f.write(f"Descrição: {descricao}\n")
            f.write("\n")
    
    print(f"Relatório detalhado salvo em: {output_file}")

def encontrar_clusters_similares(tags_data, min_tags_comuns=2):
    """Encontra clusters com tags similares."""
    
    print(f"\n" + "="*60)
    print("CLUSTERS COM TAGS SIMILARES")
    print("="*60)
    
    clusters_validos = [c for c in tags_data if 'tags_principais' in c]
    clusters_similares = []
    
    for i, cluster1 in enumerate(clusters_validos):
        for j, cluster2 in enumerate(clusters_validos[i+1:], i+1):
            tags1 = set(cluster1['tags_principais'])
            tags2 = set(cluster2['tags_principais'])
            
            tags_comuns = tags1.intersection(tags2)
            
            if len(tags_comuns) >= min_tags_comuns:
                clusters_similares.append({
                    'cluster1': cluster1['cluster_id'],
                    'cluster2': cluster2['cluster_id'],
                    'tags_comuns': list(tags_comuns),
                    'total_comuns': len(tags_comuns)
                })
    
    if clusters_similares:
        # Ordenar por número de tags em comum
        clusters_similares.sort(key=lambda x: x['total_comuns'], reverse=True)
        
        print(f"Encontrados {len(clusters_similares)} pares de clusters similares:")
        
        for similar in clusters_similares[:10]:  # Mostrar top 10
            print(f"  Clusters {similar['cluster1']} e {similar['cluster2']}: "
                  f"{similar['total_comuns']} tags em comum: {', '.join(similar['tags_comuns'])}")
    else:
        print("Nenhum cluster similar encontrado.")
    
    return clusters_similares

def main():
    """Função principal para análise das tags."""
    try:
        # Carregar dados das tags
        tags_data = carregar_tags_clusters()
        
        # Análises
        analisar_distribuicao_tags(tags_data)
        analisar_areas_direito(tags_data)
        encontrar_clusters_similares(tags_data)
        
        # Gerar relatório detalhado
        gerar_relatorio_detalhado(tags_data)
        
        print(f"\nAnálise concluída!")
        
    except Exception as e:
        print(f"Erro na análise: {e}")
        raise

if __name__ == "__main__":
    main()
