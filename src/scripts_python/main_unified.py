"""Script principal unificado para processamento de questões OAB."""

import logging
from pathlib import Path
from typing import Optional
import click

from utils.config import QUESTOES_DIR, OUTPUT_DIR
from utils.file_utils import load_all_questions, save_json, ensure_directory
from utils.clustering import QuestionClusterer

# Configurar logging
logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)

@click.group()
def cli():
    """Sistema unificado para processamento de questões OAB."""
    pass

@cli.command()
@click.option('--include-answers', is_flag=True, 
              help='Incluir respostas corretas no embedding')
@click.option('--n-clusters', type=int, default=50,
              help='Número de clusters')
@click.option('--output-file', type=str, default='clustering_results.json',
              help='Nome do arquivo de saída')
def cluster(include_answers: bool, n_clusters: int, output_file: str):
    """Realiza clustering das questões."""
    try:
        logger.info("Iniciando processo de clustering...")
        
        # Carregar questões
        questoes_dados = load_all_questions(QUESTOES_DIR)
        if not questoes_dados:
            logger.error("Nenhuma questão encontrada!")
            return
        
        # Realizar clustering
        clusterer = QuestionClusterer(include_answers=include_answers)
        cluster_labels, questoes_ids, textos_embeddings = clusterer.cluster_questions(
            questoes_dados, n_clusters
        )
        
        # Preparar resultados
        resultados = []
        for i, questao_id in enumerate(questoes_ids):
            dados_questao = questoes_dados[questao_id]
            
            resultado = {
                'id': questao_id,
                'texto_para_embedding': textos_embeddings[i],
                'dados_originais': dados_questao,
                'cluster_id': int(cluster_labels[i])
            }
            resultados.append(resultado)
        
        # Salvar resultados
        ensure_directory(OUTPUT_DIR)
        output_path = OUTPUT_DIR / output_file
        
        if save_json(resultados, output_path):
            logger.info(f"Resultados salvos em: {output_path}")
            
            # Gerar relatório
            clusterer.generate_cluster_report(resultados)
        else:
            logger.error("Erro ao salvar resultados")
    
    except Exception as e:
        logger.error(f"Erro no clustering: {e}")
        raise

@cli.command()
@click.option('--input-file', type=str, default='clustering_results.json',
              help='Arquivo de clustering para análise')
@click.option('--output-file', type=str, default='cluster_tags.json',
              help='Arquivo de saída das tags')
def generate_tags(input_file: str, output_file: str):
    """Gera tags para os clusters usando LLM."""
    try:
        from utils.tag_generator import ClusterTagGenerator
        
        logger.info("Iniciando geração de tags...")
        
        # Implementar geração de tags aqui
        # (código similar ao gerar_tags_clusters.py mas modularizado)
        
    except Exception as e:
        logger.error(f"Erro na geração de tags: {e}")
        raise

@cli.command()
@click.option('--input-dir', type=str, default=None,
              help='Diretório das questões (padrão: questoes_json)')
def classify(input_dir: Optional[str]):
    """Classifica questões por área do direito."""
    try:
        from utils.classifier import QuestionClassifier
        
        logger.info("Iniciando classificação...")
        
        # Implementar classificação aqui
        # (código similar ao classificar_questoes.py mas modularizado)
        
    except Exception as e:
        logger.error(f"Erro na classificação: {e}")
        raise

@cli.command()
@click.argument('input_file', type=click.Path(exists=True))
def parse_questions(input_file: str):
    """Extrai questões de arquivo de texto bruto."""
    try:
        from utils.parser import QuestionParser
        
        logger.info(f"Extraindo questões de: {input_file}")
        
        # Implementar parser aqui
        # (código similar ao main.py mas modularizado)
        
    except Exception as e:
        logger.error(f"Erro no parsing: {e}")
        raise

if __name__ == "__main__":
    cli()
