import argparse
import logging
import sys
from pathlib import Path

# Adiciona o diretório raiz ao path para permitir importações de outros módulos
sys.path.append(str(Path(__file__).parent))

# Importações dos handlers serão realizadas de forma lazy dentro dos subcomandos

# Configuração básica de logging
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')

def main():
    """Função principal que configura e executa o CLI."""
    parser = argparse.ArgumentParser(
        description="Ferramenta de CLI para processar e gerenciar questões de exames da OAB."
    )
    subparsers = parser.add_subparsers(dest="command", required=True, help="Comandos disponíveis")

    # --- Subcomandos ---

    # Subcomando: extract_questions (sem inserir no DB)
    parser_extract = subparsers.add_parser(
        "extract_questions",
        help="Extrai questões do PDF + gabarito, classifica e salva JSON no diretório de saída."
    )
    parser_extract.add_argument("exam_id", type=int, help="ID do Exame (ex: 43).")
    parser_extract.add_argument("pdf_path", type=str, help="Caminho para o arquivo PDF do exame.")
    parser_extract.add_argument("answer_key", type=str, help="Caminho para o arquivo de texto do gabarito.")
    def _run_extract(args):
        from extract_questions.handler import handle_extract_questions as _h
        _h(args)
    parser_extract.set_defaults(func=_run_extract)

    # Subcomando: insert_questions (somente inserir no DB)
    parser_insert = subparsers.add_parser(
        "insert_questions",
        help="Insere no banco de dados a partir de um JSON processado (ex: output/exam_43_processed.json)."
    )
    parser_insert.add_argument("json_path", type=str, help="Caminho para o arquivo JSON processado (sem embeddings).")
    parser_insert.add_argument(
        "--raw-json",
        action="store_true",
        help="Usa modo dinâmico (ignora Subjects e insere mesmo sem embeddings)."
    )
    parser_insert.add_argument(
        "--single-file",
        action="store_true",
        help="Trata apenas o arquivo JSON indicado (não varre o diretório)."
    )
    parser_insert.add_argument(
        "--ignore-clusters",
        action="store_true",
        help="Ignora campos de cluster (ClusterId/ClusterTags) mesmo que existam no JSON/tabela."
    )
    def _run_insert(args):
        from insert_questions.handler import handle_insert_questions as _h
        _h(args)
    parser_insert.set_defaults(func=_run_insert)

    # Subcomando: generate_embeddings
    parser_embed = subparsers.add_parser(
        "generate_embeddings",
        help="Gera e salva embeddings para as questões processadas no diretório de saída."
    )
    parser_embed.add_argument(
        "output_dir",
        type=str,
        help="Caminho para o diretório de saída contendo os JSONs das questões (ex: 'output/')."
    )
    def _run_embed(args):
        from embedding_generator.handler import handle_generate_embeddings as _h
        _h(args)
    parser_embed.set_defaults(func=_run_embed)

    # Subcomando: cluster_questions
    parser_cluster = subparsers.add_parser(
        "cluster_questions",
        help="Executa K-Means no dataset completo, rotula clusters (LLM) e salva ClusterId/ClusterTags."
    )
    parser_cluster.add_argument(
        "--output-dir",
        type=str,
        default=None,
        help="Diretório com JSONs de questões processadas (padrão: utils.config.OUTPUT_DIR)."
    )
    parser_cluster.add_argument(
        "--include-answers",
        action="store_true",
        help="Inclui a alternativa correta no texto para embeddings."
    )
    parser_cluster.add_argument(
        "--n-clusters",
        type=int,
        default=None,
        help="Número de clusters (padrão: utils.config.CLUSTERING_CONFIG['n_clusters'])."
    )
    parser_cluster.add_argument(
        "--auto-k",
        action="store_true",
        help="Seleciona k automaticamente via silhouette score (ignora --n-clusters se presente)."
    )
    parser_cluster.add_argument(
        "--k-min",
        type=int,
        default=2,
        help="k mínimo para busca automática (silhouette)."
    )
    parser_cluster.add_argument(
        "--k-max",
        type=int,
        default=50,
        help="k máximo para busca automática (silhouette)."
    )
    parser_cluster.add_argument(
        "--sample-size",
        type=int,
        default=4,
        help="Amostras por cluster para rotulagem com LLM (2–5 recomendado)."
    )
    parser_cluster.add_argument(
        "--overwrite",
        action="store_true",
        help="Sobrescreve arquivo clustered_questions.json se já existir."
    )
    parser_cluster.add_argument(
        "--persist-db",
        action="store_true",
    help="(Opcional) Persistir clusters e embeddings no banco de dados."
    )
    def _run_cluster(args):
        from cluster_questions.handler import handle_cluster_questions as _h
        _h(args)
    parser_cluster.set_defaults(func=_run_cluster)

    # Processa os argumentos e chama a função correspondente
    args = parser.parse_args()
    if hasattr(args, 'func'):
        args.func(args)

if __name__ == "__main__":
    main()
