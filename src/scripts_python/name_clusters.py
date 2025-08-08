# main.py (versão com o novo comando 'generate-embeddings')

import argparse
import sys
from pathlib import Path
import pyodbc

sys.path.append(str(Path(__file__).parent))

def main():
    parser = argparse.ArgumentParser(description="Sistema de gerenciamento de questões jurídicas com IA.")
    subparsers = parser.add_subparsers(dest='command', help='Comandos disponíveis', required=True)
    
    # Comandos
    subparsers.add_parser('test-connection', help='Testa a conexão com o banco de dados.')
    subparsers.add_parser('insert-questions', help='Insere novas questões a partir de arquivos JSON.')
    
    # --- NOVO COMANDO ATIVADO ---
    subparsers.add_parser('generate-embeddings', help='Gera e salva embeddings para questões que ainda não os possuem.')
    
    subparsers.add_parser('process-clusters', help='Executa o pipeline de clustering e nomeação.')
    
    args = parser.parse_args()
    
    # --- Execução dos Comandos ---
    if args.command == 'test-connection':
        # ... (lógica existente)
        try:
            from utils.config import get_connection_string
            conn = pyodbc.connect(get_connection_string())
            print("✅ Conexão com o banco de dados bem-sucedida!")
            conn.close()
        except Exception as e:
            print(f"❌ Erro ao conectar ao banco de dados: {e}")
            sys.exit(1)

    elif args.command == 'insert-questions':
        # ... (lógica existente)
        try:
            from insert_questions import main as insert_main
            insert_main()
        except ImportError:
            print("❌ Erro: O arquivo 'insert_questions.py' não foi encontrado.")
            sys.exit(1)
        except Exception as e:
            print(f"❌ Ocorreu um erro durante a inserção: {e}")
            sys.exit(1)

    elif args.command == 'generate-embeddings':
        # --- LÓGICA DO NOVO COMANDO ---
        try:
            from generate_embeddings import run_embedding_generation
            print("🚀 Iniciando geração de embeddings para novas questões...")
            run_embedding_generation()
            print("✅ Processo de geração de embeddings finalizado.")
        except ImportError:
            print("❌ Erro: O arquivo 'generate_embeddings.py' não foi encontrado.")
            sys.exit(1)
        except Exception as e:
            print(f"❌ Ocorreu um erro durante a geração de embeddings: {e}")
            sys.exit(1)

    elif args.command == 'process-clusters':
        # ... (lógica existente)
        try:
            from gerar_e_nomear_clusters import run_pipeline
            print("🚀 Iniciando pipeline de clustering e nomeação...")
            run_pipeline()
            print("✅ Pipeline de clustering finalizado com sucesso.")
        except ImportError:
            print("❌ Erro: O arquivo 'gerar_e_nomear_clusters.py' não foi encontrado.")
            sys.exit(1)
        except Exception as e:
            print(f"❌ Ocorreu um erro durante o pipeline de clustering: {e}")
            sys.exit(1)

if __name__ == "__main__":
    main()