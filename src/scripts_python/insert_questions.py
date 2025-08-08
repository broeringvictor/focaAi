# insert_questions.py (Versão Definitiva)

import json
import pyodbc
import uuid
import logging
from tqdm import tqdm

from utils.config import QUESTOES_DIR, get_connection_string
from utils.file_utils import load_all_questions

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

def create_subjects_map(cursor):
    """Mapeia o ID numérico da Área para o ID (GUID) do Subject no banco."""
    logger.info("Mapeando IDs da tabela Subjects...")
    subject_map = {}
    try:
        cursor.execute("SELECT Id, AreaDoDireito FROM Subjects")
        for row in cursor.fetchall():
            subject_map[row.AreaDoDireito] = row.Id
        logger.info(f"Mapeados {len(subject_map)} subjects.")
        return subject_map
    except pyodbc.ProgrammingError:
        logger.error("ERRO: A tabela 'Subjects' ou a coluna 'AreaDoDireito' não foi encontrada.")
        return None

def main():
    """Insere novas questões, verificando a existência pelo enunciado para evitar duplicatas."""
    logger.info("🚀 Iniciando processo de inserção de novas questões...")
    conn = None
    try:
        conn = pyodbc.connect(get_connection_string())
        cursor = conn.cursor()

        # --- 1. VERIFICAÇÃO DE EXISTÊNCIA (LÓGICA ADITIVA) ---
        # Pega os enunciados de todas as questões já existentes para evitar duplicatas.
        logger.info("Verificando enunciados de questões já existentes no banco de dados...")
        cursor.execute("SELECT Statement FROM Question")
        existing_statements = {row.Statement for row in cursor.fetchall()}
        logger.info(f"Encontradas {len(existing_statements)} questões existentes.")

        subjects_map = create_subjects_map(cursor)
        if subjects_map is None:
            raise Exception("Não foi possível mapear Subjects. Verifique a tabela.")

        questoes_dados = load_all_questions(QUESTOES_DIR)
        if not questoes_dados:
            logger.info("📂 Nenhum arquivo de questão encontrado.")
            return
        
        logger.info(f"📄 Encontrados {len(questoes_dados)} arquivos JSON para verificar.")

        questoes_para_inserir = []
        skipped_count = 0
        failed_count = 0
        
        for file_name, question_data in tqdm(questoes_dados.items(), desc="Verificando e preparando questões"):
            try:
                statement = question_data.get("Statement")
                # Pula a questão se o enunciado já existir no banco
                if not statement or statement in existing_statements:
                    skipped_count += 1
                    continue

                # --- 2. VALIDAÇÃO ROBUSTA DOS DADOS ---
                correct_answer_map = {"A": 0, "B": 1, "C": 2, "D": 3}
                correct_answer = correct_answer_map.get(question_data.get("CorrectAnswer"))
                area_id_numerico = question_data.get("AreaDoDireito")
                subject_id = subjects_map.get(area_id_numerico)

                # Valida se todos os dados necessários estão presentes e corretos
                if subject_id is None or correct_answer is None:
                    logger.warning(f"Dados inválidos ou ausentes no arquivo '{file_name}'. Questão ignorada.")
                    failed_count += 1
                    continue

                # --- 3. GERAÇÃO DE ID VÁLIDO ---
                # Gera um novo GUID válido, resolvendo o 'DataError'.
                question_id = str(uuid.uuid4())

                questoes_para_inserir.append((
                    question_id,
                    statement,
                    question_data.get("AlternativeA"),
                    question_data.get("AlternativeB"),
                    question_data.get("AlternativeC"),
                    question_data.get("AlternativeD"),
                    correct_answer,
                    subject_id,
                    question_data.get("ExamId")
                ))
            except Exception as e:
                failed_count += 1
                logger.error(f"Erro inesperado ao processar {file_name}: {e}")
        
        logger.info(f"Verificação concluída. {skipped_count} questões já existiam e foram ignoradas.")
        if failed_count > 0:
            logger.warning(f"{failed_count} questões foram ignoradas por dados inválidos.")

        if not questoes_para_inserir:
            logger.info("✅ Nenhuma questão nova para inserir. O banco de dados já está atualizado.")
            return

        logger.info(f"Preparando para inserir {len(questoes_para_inserir)} novas questões...")
        
        BATCH_SIZE = 20
        insert_sql = """
            INSERT INTO Question (Id, Statement, AlternativeA, AlternativeB, AlternativeC, AlternativeD, CorrectAnswer, SubjectsId, ExamId)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?);
        """
        cursor.fast_executemany = True
        
        for i in tqdm(range(0, len(questoes_para_inserir), BATCH_SIZE), desc="Inserindo Lotes no BD"):
            batch = questoes_para_inserir[i:i + BATCH_SIZE]
            cursor.executemany(insert_sql, batch)

        conn.commit()
        logger.info(f"✅ Sucesso! {len(questoes_para_inserir)} novas questões foram inseridas.")

    except Exception as e:
        logger.error(f"❌ Erro crítico durante a execução: {e}", exc_info=True)
        if conn:
            conn.rollback()
    finally:
        if conn:
            conn.close()
            logger.info("🔌 Conexão com o banco de dados fechada.")

if __name__ == "__main__":
    main()