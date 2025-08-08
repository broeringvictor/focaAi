"""Core utilities for extracting text, structuring questions, applying answer keys,
and saving results. Kept independent from CLI handlers for reuse and testing."""

from __future__ import annotations

import json
import logging
import re
from pathlib import Path
from typing import Any, Dict, List, Optional

logger = logging.getLogger(__name__)


def extract_and_clean_pdf(pdf_path: Path, fz_module) -> Optional[str]:
    """Extracts text from a PDF using a provided PyMuPDF-like module and performs light cleanup.

    Args:
        pdf_path: Path to the PDF file.
        fz_module: The fitz-like module (PyMuPDF). Allows tests to monkeypatch easily.

    Returns:
        The cleaned text, or None if extraction cannot be performed.
    """
    if fz_module is None:
        return None

    doc = fz_module.open(pdf_path)
    try:
        text = "".join(page.get_text() for page in doc)
    finally:
        # Ensure we close even if get_text fails
        try:
            doc.close()
        except Exception:
            pass

    # Attempt to trim header content until first question marker
    match = re.search(r'(?im)(?:^|\n)\s*(?:QUESTÃO\s+0?1|1\b)', text)
    if match:
        text = text[match.start():]

    # Remove common footers or artifacts, but preserve newlines for regex anchors
    text = re.sub(r'Tipo Branca – Página \d+', '', text)
    text = re.sub(r' + ', ' ', text).strip()

    return text


def structure_questions_from_text(text: str) -> List[Dict[str, Any]]:
    """Parses raw cleaned text into a list of question dicts without ExamId.

    Each dict will include: QuestionNumber, Statement, AlternativeA-D, CorrectAnswer=None, AreaId=None.
    """
    logger.info("Estruturando questões...")
    pattern = re.compile(
        r'^(\d+)\s+(.*?)(?=\(A\))\(A\)(.*?)(?=\(B\))\(B\)(.*?)(?=\(C\))\(C\)(.*?)(?=\(D\))\(D\)(.*?)(?=\n^\d+\s|\Z)',
        re.MULTILINE | re.DOTALL,
    )
    questions: List[Dict[str, Any]] = []
    for match in pattern.finditer(text):
        q_num = int(match.group(1))
        questions.append(
            {
                "QuestionNumber": q_num,
                "Statement": match.group(2).strip(),
                "AlternativeA": match.group(3).strip(),
                "AlternativeB": match.group(4).strip(),
                "AlternativeC": match.group(5).strip(),
                "AlternativeD": match.group(6).strip(),
                "CorrectAnswer": None,
                "AreaId": None,
            }
        )
    logger.info("%d questões estruturadas.", len(questions))
    return questions


def apply_answer_key(questions: List[Dict[str, Any]], answer_key_path: Path) -> None:
    """Reads an answer key file and fills the CorrectAnswer field on questions in-place."""
    logger.info("Aplicando gabarito...")
    answer_key: Dict[int, str] = {}
    with open(answer_key_path, 'r', encoding='utf-8') as f:
        for line in f:
            if ':' in line:
                num, answer = line.split(':', 1)
                try:
                    answer_key[int(num.strip())] = answer.strip().upper()
                except ValueError:
                    continue

    for q in questions:
        q_num = q.get("QuestionNumber")
        if isinstance(q_num, int) and q_num in answer_key:
            q["CorrectAnswer"] = answer_key[q_num]


def save_processed_questions(questions: List[Dict[str, Any]], exam_id: int, output_dir: Optional[Path] = None) -> Path:
    """Saves questions to a JSON file under output directory and returns the path."""
    output_dir = output_dir or Path("../output")
    output_dir.mkdir(exist_ok=True)
    output_path = output_dir / f"exam_{exam_id}_processed.json"
    with open(output_path, 'w', encoding='utf-8') as f:
        json.dump(questions, f, indent=2, ensure_ascii=False)
    logger.info("Questões processadas salvas em: %s", output_path)
    return output_path
