"""Funções para classificar questões separadas do handler.

Este módulo mantém a classificação isolada para que o handler atue só como orquestrador.
"""

import logging
from typing import Any, Dict, List

try:
    from utils.clustering import QuestionClassifier
except Exception:
    QuestionClassifier = None  # type: ignore

logger = logging.getLogger(__name__)


def classify_questions(questions: List[Dict[str, Any]]) -> None:
    """Classifica uma lista de questões in-place atribuindo AreaId.

    Se a dependência de classificação não estiver disponível, simplesmente não altera as questões.
    """
    if not questions:
        return

    if QuestionClassifier is None:
        logger.info("Classificador indisponível; pulando classificação.")
        return

    classifier = QuestionClassifier()
    for q in questions:
        try:
            q["AreaId"] = classifier.classify_question_area(q)
        except Exception as e:
            logger.warning("Falha ao classificar questão %s: %s", q.get("QuestionNumber"), e)

__all__ = ["classify_questions"]
