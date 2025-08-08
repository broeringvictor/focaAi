import argparse
import logging
import sys
from pathlib import Path

# Adiciona o diretório raiz ao path para permitir importações de outros módulos
sys.path.append(str(Path(__file__).parent))

# Importa os handlers de seus respectivos módulos
from extract_questions.handler import handle_extract_questions
from insert_questions.handler import handle_insert_questions
from embedding_generator.handler import handle_generate_embeddings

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
    parser_extract.set_defaults(func=handle_extract_questions)

    # Subcomando: insert_questions (somente inserir no DB)
    parser_insert = subparsers.add_parser(
        "insert_questions",
        help="Insere no banco de dados a partir de um JSON processado (ex: output/exam_43_processed.json)."
    )
    parser_insert.add_argument("json_path", type=str, help="Caminho para o arquivo JSON processado.")
    parser_insert.set_defaults(func=handle_insert_questions)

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
    parser_embed.set_defaults(func=handle_generate_embeddings)

    # Processa os argumentos e chama a função correspondente
    args = parser.parse_args()
    if hasattr(args, 'func'):
        args.func(args)

if __name__ == "__main__":
    main()
