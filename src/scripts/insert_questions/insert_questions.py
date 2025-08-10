# insert_questions.py (Versão Definitiva)

import pyodbc
import uuid
import logging
from tqdm import tqdm
from typing import Dict, List, Tuple, Any, Set, Optional

from utils.config import get_connection_string
from utils.file_utils import load_all_questions

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

def create_subjects_map(cursor) -> Dict[int, str]:
    """Mapeia o ID numérico da Área para o ID (GUID) do Subject no banco.

    Retorna dicionário vazio caso a tabela/coluna não exista (tornando opcional a dependência de Subjects).
    """
    subject_map: Dict[int, str] = {}
    try:
        cursor.execute("SELECT Id, AreaDoDireito FROM Subjects")
        for row in cursor.fetchall():
            subject_map[row.AreaDoDireito] = row.Id
        if subject_map:
            logger.info("Mapeados %d subjects.", len(subject_map))
        else:
            logger.warning("Tabela Subjects encontrada mas vazia.")
    except pyodbc.ProgrammingError:
        logger.info("Tabela 'Subjects' ausente ou coluna 'AreaDoDireito' não existe. Prosseguindo sem Subjects.")
    return subject_map


def get_question_table_columns(cursor) -> Set[str]:
    """Obtém dinamicamente as colunas da tabela Question para construção flexível do INSERT."""
    try:
        cursor.execute("SELECT * FROM Question WHERE 1=0")
        return {col[0] for col in cursor.description}
    except Exception as e:
        logger.error("Não foi possível inspecionar colunas da tabela Question: %s", e)
        return set()


def build_insert_payload(question_data: Dict[str, Any], subjects_map: Dict[int, str], existing_statements: Set[str], available_columns: Set[str]) -> Optional[Tuple[List[str], List[Any]]]:
    """Constroi dinamicamente a lista de colunas e valores para INSERT.

    Regras:
    - Sempre inclui campos básicos.
    - Inclui 'SubjectsId' apenas se existir na tabela.
    - Inclui 'AreaId' se existir (usando AreaDoDireito/AreaId do JSON).
    - Inclui 'ClusterId' se existir e vier no JSON.
    - Ignora questão se enunciado duplicado ou dados centrais faltando.
    """
    statement = question_data.get("Statement")
    if not statement or statement in existing_statements:
        return None

    correct_answer_map = {"A": 0, "B": 1, "C": 2, "D": 3}
    ans_letter = question_data.get("CorrectAnswer")
    if not isinstance(ans_letter, str):
        return None
    correct_answer = correct_answer_map.get(ans_letter)
    if correct_answer is None:
        return None

    cols: List[str] = [
        "Id", "Statement", "AlternativeA", "AlternativeB", "AlternativeC", "AlternativeD", "CorrectAnswer"
    ]
    vals: List[Any] = [
        str(uuid.uuid4()),
        statement,
        question_data.get("AlternativeA"),
        question_data.get("AlternativeB"),
        question_data.get("AlternativeC"),
        question_data.get("AlternativeD"),
        correct_answer,
    ]

    # SubjectsId (opcional)
    if "SubjectsId" in available_columns:
        area_id_numerico = question_data.get("AreaDoDireito") or question_data.get("AreaId")
        subject_id = subjects_map.get(area_id_numerico) if isinstance(area_id_numerico, int) else None
        if subject_id is None:
            return None  # descarta se não mapeou
        cols.append("SubjectsId")
        vals.append(subject_id)

    # AreaId direto (se a tabela agora possuir AreaId independente de Subjects)
    if "AreaId" in available_columns:
        area_id = question_data.get("AreaDoDireito") or question_data.get("AreaId")
        cols.append("AreaId")
        vals.append(area_id)

    # ClusterId opcional
    if "ClusterId" in available_columns:
        cluster_id = question_data.get("ClusterId") or question_data.get("Cluster")
        cols.append("ClusterId")
        vals.append(cluster_id)

    # ExamId opcional
    if "ExamId" in available_columns:
        cols.append("ExamId")
        vals.append(question_data.get("ExamId"))

    return cols, vals

def main(questoes_dir):
    """Insere novas questões, verificando a existência pelo enunciado para evitar duplicatas."""
    logger.info("🚀 Iniciando processo de inserção de novas questões...")
    conn = None
    try:
        conn = pyodbc.connect(get_connection_string())
        cursor = conn.cursor()

        # Descobrir colunas atuais da tabela Question
        question_columns = get_question_table_columns(cursor)
        logger.info("Colunas detectadas em Question: %s", sorted(question_columns))

        # --- 1. VERIFICAÇÃO DE EXISTÊNCIA (LÓGICA ADITIVA) ---
        logger.info("Verificando enunciados de questões já existentes no banco de dados...")
        try:
            cursor.execute("SELECT Statement FROM Question")
            existing_statements = {row.Statement for row in cursor.fetchall()}
        except Exception as e:
            logger.error("Falha ao obter enunciados existentes: %s", e)
            existing_statements = set()
        logger.info("Encontradas %d questões existentes.", len(existing_statements))

        # Mapeamento de subjects só se a coluna existir
        subjects_map = create_subjects_map(cursor) if "SubjectsId" in question_columns else {}

        questoes_dados = load_all_questions(questoes_dir)
        if not questoes_dados:
            logger.info("📂 Nenhum arquivo de questão encontrado.")
            return
        
        logger.info("📄 Encontrados %d arquivos JSON para verificar.", len(questoes_dados))

        questoes_para_inserir: List[Tuple[List[str], List[Any]]] = []
        skipped_count = 0
        failed_count = 0

        for file_name, question_data in tqdm(questoes_dados.items(), desc="Verificando e preparando questões"):
            try:
                payload = build_insert_payload(question_data, subjects_map, existing_statements, question_columns)
                if payload is None:
                    skipped_count += 1
                    continue
                questoes_para_inserir.append(payload)
            except Exception as e:
                failed_count += 1
                logger.error("Erro inesperado ao processar %s: %s", file_name, e)

        logger.info("Verificação concluída. %d questões já existiam e foram ignoradas.", skipped_count)
        if failed_count > 0:
            logger.warning("%d questões foram ignoradas por dados inválidos.", failed_count)

        if not questoes_para_inserir:
            logger.info("✅ Nenhuma questão nova para inserir. O banco de dados já está atualizado.")
            return

        logger.info("Preparando para inserir %d novas questões...", len(questoes_para_inserir))

        BATCH_SIZE = 20
        cursor.fast_executemany = True

        for i in tqdm(range(0, len(questoes_para_inserir), BATCH_SIZE), desc="Inserindo Lotes no BD"):
            batch = questoes_para_inserir[i:i + BATCH_SIZE]
            grouped: Dict[Tuple[str, ...], List[List[Any]]] = {}
            for cols, vals in batch:
                grouped.setdefault(tuple(cols), []).append(vals)
            for cols_tuple, values_list in grouped.items():
                placeholders = ", ".join(["?"] * len(cols_tuple))
                cols_sql = ", ".join(cols_tuple)
                insert_sql = f"INSERT INTO Question ({cols_sql}) VALUES ({placeholders})"
                cursor.executemany(insert_sql, values_list)

        conn.commit()
        logger.info("✅ Sucesso! %d novas questões foram inseridas.", len(questoes_para_inserir))

    except Exception as e:
        logger.error("❌ Erro crítico durante a execução: %s", e, exc_info=True)
        if conn:
            conn.rollback()
    finally:
        if conn:
            conn.close()
            logger.info("🔌 Conexão com o banco de dados fechada.")

