"""Pacote de utilitários para processamento de questões OAB."""

from .config import AREAS_DIREITO, CLUSTERING_CONFIG, LLM_CONFIG
from .file_utils import load_json, save_json, load_all_questions
from .text_processing import preparar_texto_para_embedding, format_question_for_llm
from .openai_client import OpenAIClient
from .clustering import QuestionClusterer

__all__ = [
    'AREAS_DIREITO',
    'CLUSTERING_CONFIG', 
    'LLM_CONFIG',
    'load_json',
    'save_json',
    'load_all_questions',
    'preparar_texto_para_embedding',
    'format_question_for_llm',
    'OpenAIClient',
    'QuestionClusterer'
]
