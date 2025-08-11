# insert_questions.py (Versão Definitiva)

import pyodbc
import uuid
import logging
from datetime import date
from tqdm import tqdm
from typing import Dict, List, Tuple, Any, Set, Optional

from utils.config import get_connection_string
from utils.file_utils import load_all_questions

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

# Flag global (ajustada pelo handler) para ignorar clusters
IGNORE_CLUSTERS = False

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
    if not IGNORE_CLUSTERS and "ClusterId" in available_columns:
        cluster_id = question_data.get("ClusterId") or question_data.get("Cluster")
        cols.append("ClusterId")
        vals.append(cluster_id)

    # ExamId opcional
    if "ExamId" in available_columns:
        ex_val = question_data.get("ExamId")
        # Se ainda for int (falha ao converter), omite para evitar conflito de tipo
        if not isinstance(ex_val, int):
            cols.append("ExamId")
            vals.append(ex_val)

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

        # --- 2. PREPARO DE MAPA DE EXAMES (quando ExamId é inteiro no JSON mas banco exige GUID) ---
        exam_id_is_column = "ExamId" in question_columns
        exam_guid_map: Dict[int, str] = {}
        if exam_id_is_column:
            # Detectar valores numéricos distintos
            numeric_exam_ids = set()
            for qd in questoes_dados.values():
                ex_val = qd.get("ExamId")
                if isinstance(ex_val, int):
                    numeric_exam_ids.add(ex_val)
            if numeric_exam_ids:
                logger.info("Detectados ExamId numéricos: %s — criando/obtendo GUIDs.", sorted(numeric_exam_ids))
                # Buscar exames existentes por Name padronizado
                existing_exam_name_to_id: Dict[str, str] = {}
                try:
                    cursor.execute("SELECT Id, Name FROM Exam")
                    for row in cursor.fetchall():
                        existing_exam_name_to_id[row.Name] = row.Id
                except Exception as ex:
                    logger.warning("Falha ao ler tabela Exam: %s", ex)
                for num in numeric_exam_ids:
                    expected_name = f"Exame OAB {num}"
                    guid = existing_exam_name_to_id.get(expected_name)
                    if not guid:
                        # GUID determinístico para reprodutibilidade mesmo se inserção falhar
                        guid = str(uuid.uuid5(uuid.NAMESPACE_DNS, f"exam:{num}"))
                        try:
                            # Tentar com parâmetros normalmente
                            cursor.execute(
                                "INSERT INTO Exam (Id, Name, Year) VALUES (?, ?, ?)",
                                guid, expected_name, date.today()
                            )
                            logger.info("Criado Exam '%s' (%s)", expected_name, guid)
                        except Exception as ex:
                            logger.warning("Falha ao criar Exam %s via parâmetros (%s) — tentando SQL literal.", expected_name, ex)
                            try:
                                date_literal = date.today().isoformat()
                                cursor.execute(f"INSERT INTO Exam (Id, Name, Year) VALUES ('{guid}', ?, '{date_literal}')", expected_name)
                                logger.info("Criado Exam '%s' (%s) via literal.", expected_name, guid)
                            except Exception as ex2:
                                logger.error("Não foi possível criar Exam %s: %s (prosseguindo, mas FK pode falhar)", expected_name, ex2)
                    exam_guid_map[num] = guid
                # Commit parcial para garantir FK
                conn.commit()
        
        # Normalizar ExamId em dados antes de montar payloads
        if exam_guid_map:
            for qd in questoes_dados.values():
                ex_val = qd.get("ExamId")
                if isinstance(ex_val, int) and ex_val in exam_guid_map:
                    qd["ExamId"] = exam_guid_map[ex_val]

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
                # Heurística: ordenar para que a primeira linha tenha os maiores comprimentos de strings
                def _total_len(row: List[Any]) -> int:
                    s = 0
                    for v in row:
                        if isinstance(v, str):
                            s += len(v)
                    return s
                values_list.sort(key=_total_len, reverse=True)

                # Truncar campos longos conhecidos (Alternatives 1000 chars) para evitar erro de truncamento
                alt_cols = {"AlternativeA", "AlternativeB", "AlternativeC", "AlternativeD"}
                max_alt_len = 1000
                col_index = {c: idx for idx, c in enumerate(cols_tuple)}
                for row in values_list:
                    for ac in alt_cols:
                        idx = col_index.get(ac)
                        if idx is not None and isinstance(row[idx], str) and len(row[idx]) > max_alt_len:
                            logger.warning("Truncando %s de %d para %d caracteres", ac, len(row[idx]), max_alt_len)
                            row[idx] = row[idx][:max_alt_len]

                placeholders = ", ".join(["?"] * len(cols_tuple))
                cols_sql = ", ".join(cols_tuple)
                insert_sql = f"INSERT INTO Question ({cols_sql}) VALUES ({placeholders})"
                try:
                    cursor.executemany(insert_sql, values_list)
                except pyodbc.ProgrammingError as ex:
                    # Fallback: tentar sem fast_executemany linha a linha para identificar culpado
                    logger.error("Falha em executemany (tentando fallback individual): %s", ex)
                    fe_state = cursor.fast_executemany
                    cursor.fast_executemany = False
                    stmt_idx = col_index.get('Statement')
                    for row in values_list:
                        try:
                            cursor.execute(insert_sql, row)
                        except pyodbc.ProgrammingError as ex_row:
                            preview = '<sem>'
                            if isinstance(stmt_idx, int) and 0 <= stmt_idx < len(row):
                                val = row[stmt_idx]
                                if isinstance(val, str):
                                    preview = val[:60]
                            logger.error("Falha ao inserir linha (Statement=%s): %s", preview, ex_row)
                    cursor.fast_executemany = fe_state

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

