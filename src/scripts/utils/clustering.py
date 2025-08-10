
"""Módulo para operações de clustering e classificação de questões."""

import logging
import re
from typing import Dict, List, Any, Optional
import numpy as np
from sklearn.cluster import KMeans

from .config import CLUSTERING_CONFIG, AREAS_DIREITO, LLM_CONFIG
from .openai_client import OpenAIClient
from .text_processing import preparar_texto_para_embedding, format_question_for_llm

logger = logging.getLogger(__name__)

def _normalize_text(text: str) -> str:
    """Remove accents and converts to uppercase for consistent matching."""
    if not text:
        return ""
    text = text.upper()
    text = re.sub(r'[ÁÀÂÃ]', 'A', text)
    text = re.sub(r'[ÉÈÊ]', 'E', text)
    text = re.sub(r'[ÍÌÎ]', 'I', text)
    text = re.sub(r'[ÓÒÔÕ]', 'O', text)
    text = re.sub(r'[ÚÙÛ]', 'U', text)
    text = re.sub(r'[Ç]', 'C', text)
    return text

class QuestionClassifier:
    """Classe para classificação de questões usando LLM."""
    
    def __init__(self):
        self.client = OpenAIClient()
        self.area_map = {_normalize_text(name): id for id, name in AREAS_DIREITO.items()}
        self.synonyms = {
            _normalize_text("DIREITO_PROCESSUAL_CIVIL"): _normalize_text("PROCESSO_CIVIL"),
            _normalize_text("ÉTICA"): _normalize_text("ETICA"),
        }

    def classify_question_area(self, question_data: Dict[str, Any]) -> Optional[int]:
        """Classifica uma única questão em uma área do direito."""
        formatted_question = format_question_for_llm(question_data)

        prompt = (
            "Analise a seguinte questão de múltipla escolha e classifique-a em uma das seguintes áreas do direito:\n\n"
            f"{', '.join(AREAS_DIREITO.values())}\n\n"
            "Questão:\n"
            f"{formatted_question}\n\n"
            "Responda apenas com o nome exato da área do direito (ex: DIREITO_CIVIL).\n Reflita antes de Responder, se a questão é sobre direito material ou processual, pois há diferenças importantes entre elas."
        )

        try:
            response = self.client.get_chat_completion(prompt, model=LLM_CONFIG['classification_model'])
            if not response:
                return None

            area_name = _normalize_text(response.strip())

            if area_name in self.synonyms:
                area_name = self.synonyms[area_name]

            if area_name in self.area_map:
                logger.info("Questão %s classificada como: %s", question_data.get('QuestionNumber'), area_name)
                return self.area_map[area_name]
            else:
                logger.warning(
                    "LLM retornou área desconhecida: '%s' (normalizado: '%s')",
                    response.strip(),
                    area_name,
                )
                return None
        except Exception as e:
            logger.error("Erro ao classificar questão com LLM: %s", e)
            return None

class QuestionClusterer(QuestionClassifier):
    """Classe para clustering e classificação de questões."""
    
    def __init__(self, include_answers: bool = False):
        super().__init__()
        self.include_answers = include_answers

    def cluster_and_classify(self, questions_data: Dict[str, Dict[str, Any]], n_clusters: int = None) -> List[Dict[str, Any]]:
        """Executa clustering e depois classifica cada cluster."""
        n_clusters = n_clusters or CLUSTERING_CONFIG["n_clusters"]
        
        texts, ids = [], []
        for q_id, data in questions_data.items():
            text = preparar_texto_para_embedding(data, self.include_answers)
            if text.strip():
                texts.append(text)
                ids.append(q_id)

        if not texts: raise ValueError("Nenhum texto válido para clustering.")

        embeddings = self.client.generate_embeddings(texts)
        if embeddings is None: raise RuntimeError("Falha ao gerar embeddings.")

        cluster_labels = self._apply_kmeans(embeddings, n_clusters)
        
        clusters: Dict[int, List[Dict[str, Any]]] = {i: [] for i in range(n_clusters)}
        for i, q_id in enumerate(ids):
            clusters[cluster_labels[i]].append(questions_data[q_id])

        classified_questions = []
        for cluster_id, questions_in_cluster in clusters.items():
            for question in questions_in_cluster:
                area_id = self.classify_question_area(question)
                question['AreaId'] = area_id
                question['ClusterId'] = cluster_id
                classified_questions.append(question)
        
        return classified_questions

    def _apply_kmeans(self, embeddings: np.ndarray, n_clusters: int) -> np.ndarray:
        if len(embeddings) < n_clusters: n_clusters = max(1, len(embeddings))
        kmeans = KMeans(n_clusters=n_clusters, random_state=CLUSTERING_CONFIG["random_state"], n_init='auto')
        return kmeans.fit_predict(embeddings)
