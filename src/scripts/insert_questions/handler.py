import argparse
import logging
from pathlib import Path
import json
import uuid
from typing import Dict, Any, List

import pyodbc
from tqdm import tqdm

from utils.config import get_connection_string
from insert_questions import insert_questions as dynamic_insert
import tempfile

logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)


def _load_processed_questions(json_path: Path) -> List[Dict[str, Any]]:
    if not json_path.is_file():
        raise FileNotFoundError(f"Arquivo JSON não encontrado: {json_path}")
    with open(json_path, 'r', encoding='utf-8') as f:
        data = json.load(f)
        if isinstance(data, dict) and 'questions' in data:
            return data['questions']
        if isinstance(data, list):
            return data
        raise ValueError("Formato de JSON inválido: esperado lista de questões ou objeto com 'questions'")


def _map_subjects(cursor) -> Dict[int, str]:
    logger.info("Mapeando IDs da tabela Subjects...")
    subject_map: Dict[int, str] = {}
    cursor.execute("SELECT Id, AreaDoDireito FROM Subjects")
    for row in cursor.fetchall():
        subject_map[row.AreaDoDireito] = row.Id
    logger.info("Mapeados %d subjects.", len(subject_map))
    return subject_map


def insert_questions_from_json(json_path: Path):
    conn = None
    try:
        conn = pyodbc.connect(get_connection_string())
        cursor = conn.cursor()

        # Enunciados existentes p/ evitar duplicatas
        cursor.execute("SELECT Statement FROM Question")
        existing = {row.Statement for row in cursor.fetchall()}

        subjects_map = _map_subjects(cursor)

        questions = _load_processed_questions(json_path)
        if not questions:
            logger.info("Nenhuma questão encontrada no JSON.")
            return

        to_insert = []
        skipped = 0
        failed = 0

        correct_answer_map = {"A": 0, "B": 1, "C": 2, "D": 3}

        for q in tqdm(questions, desc="Preparando questões"):
            try:
                statement = q.get("Statement")
                if not statement or statement in existing:
                    skipped += 1
                    continue

                area_numeric_val = q.get("AreaDoDireito") or q.get("AreaId")
                area_numeric = area_numeric_val if isinstance(area_numeric_val, int) else None
                subject_id = subjects_map.get(area_numeric) if area_numeric is not None else None
                ca_val = q.get("CorrectAnswer")
                ca_key = ca_val if isinstance(ca_val, str) else None
                correct_answer = correct_answer_map.get(ca_key) if ca_key is not None else None

                if subject_id is None or correct_answer is None:
                    failed += 1
                    continue

                question_id = str(uuid.uuid4())
                to_insert.append((
                    question_id,
                    statement,
                    q.get("AlternativeA"), q.get("AlternativeB"), q.get("AlternativeC"), q.get("AlternativeD"),
                    correct_answer,
                    subject_id,
                    q.get("ExamId")
                ))
            except Exception as e:
                failed += 1
                logger.error("Erro ao preparar questão: %s", e)

        if not to_insert:
            logger.info("Nenhuma nova questão para inserir.")
            return

        insert_sql = (
            """
            INSERT INTO Question (Id, Statement, AlternativeA, AlternativeB, AlternativeC, AlternativeD, CorrectAnswer, SubjectsId, ExamId)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?);
            """
        )
        cursor.fast_executemany = True
        BATCH_SIZE = 20
        for i in tqdm(range(0, len(to_insert), BATCH_SIZE), desc="Inserindo lotes"):
            batch = to_insert[i:i + BATCH_SIZE]
            cursor.executemany(insert_sql, batch)

        conn.commit()
        logger.info("Sucesso! %d questões inseridas. Ignoradas: %d. Falhas: %d.", len(to_insert), skipped, failed)

    except Exception as e:
        logger.error("Erro crítico: %s", e, exc_info=True)
        if conn:
            conn.rollback()
    finally:
        if conn:
            conn.close()


def handle_insert_questions(args: argparse.Namespace):
    try:
        json_path = Path(args.json_path)
        if getattr(args, "raw_json", False):
            # Ajustar flag global para ignorar clusters se solicitado
            if getattr(args, "ignore_clusters", False):
                # dynamic_insert é o módulo; ajustar flag global
                try:
                    dynamic_insert.IGNORE_CLUSTERS = True  # type: ignore[attr-defined]
                    logger.info("Ignorando campos de Cluster (ClusterId/ClusterTags).")
                except AttributeError:
                    logger.warning("Não foi possível ajustar IGNORE_CLUSTERS (atributo ausente).")

            if getattr(args, "single_file", False) and json_path.is_file():
                logger.info("Modo --raw-json + --single-file: carregando somente %s", json_path.name)
                with tempfile.TemporaryDirectory() as tmpd:
                    target = Path(tmpd) / json_path.name
                    target.write_text(json_path.read_text(encoding='utf-8'), encoding='utf-8')
                    dynamic_insert.main(Path(tmpd))
            else:
                base = json_path if json_path.is_dir() else json_path.parent
                logger.info("Modo --raw-json: inserindo dinamicamente em %s", base)
                dynamic_insert.main(base)
        else:
            insert_questions_from_json(json_path)
    except Exception as e:
        logger.critical("Erro inesperado: %s", e, exc_info=True)
