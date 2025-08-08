"""Utilitários para processamento de texto."""

import re
import logging
from typing import Dict, Any

logger = logging.getLogger(__name__)

def clean_line(line: str) -> str:
    """Remove tags HTML e espaços desnecessários."""
    cleaned = re.sub(r'<[^>]*>', '', line)
    return cleaned.strip()

def preparar_texto_para_embedding(dados_questao: Dict[str, Any], 
                                include_answer: bool = False) -> str:
    """
    Prepara texto da questão para embedding.
    
    Args:
        dados_questao: Dados da questão
        include_answer: Se deve incluir a resposta correta
    """
    try:
        enunciado = dados_questao.get('Statement', '')
        alt_a = dados_questao.get('AlternativeA', '')
        alt_b = dados_questao.get('AlternativeB', '')
        alt_c = dados_questao.get('AlternativeC', '')
        alt_d = dados_questao.get('AlternativeD', '')
        
        texto_completo = f"""Enunciado: {enunciado}
Alternativas: A) {alt_a} B) {alt_b} C) {alt_c} D) {alt_d}"""
        
        if include_answer:
            resposta_correta = dados_questao.get('CorrectAnswer', '')
            if resposta_correta:
                alternativas = {'A': alt_a, 'B': alt_b, 'C': alt_c, 'D': alt_d}
                resposta_texto = alternativas.get(resposta_correta, '')
                texto_completo += f"\nResposta Correta: {resposta_texto}"
        
        return texto_completo.strip()
    except Exception as e:
        logger.error("Erro ao preparar texto para embedding: %s", e)
        return ""

def format_question_for_llm(dados_questao: Dict[str, Any]) -> str:
    """Formata questão para análise do LLM."""
    return (
        f"Statement: {dados_questao.get('Statement', '')}\n"
        f"AlternativeA: {dados_questao.get('AlternativeA', '')}\n"
        f"AlternativeB: {dados_questao.get('AlternativeB', '')}\n"
        f"AlternativeC: {dados_questao.get('AlternativeC', '')}\n"
        f"AlternativeD: {dados_questao.get('AlternativeD', '')}"
    )
