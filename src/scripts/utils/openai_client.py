"""Cliente OpenAI unificado para embeddings e chat."""
import logging
import time
from typing import List, Optional
import numpy as np
from openai import OpenAI
from tqdm import tqdm

from .config import LLM_CONFIG, OPENAI_API_KEY, CLUSTERING_CONFIG, RATE_LIMIT_CONFIG

logger = logging.getLogger(__name__)

class OpenAIClient:
    """Cliente unificado para operações OpenAI."""
    
    def __init__(self):
        if not OPENAI_API_KEY:
            raise ValueError("OPENAI_API_KEY não encontrada")
        self.client = OpenAI(api_key=OPENAI_API_KEY)
    
    def generate_embeddings(self, textos: List[str], 
                          model: str = None) -> Optional[np.ndarray]:
        """
        Gera embeddings para uma lista de textos.
        
        Args:
            textos: Lista de textos para gerar embeddings
            model: Modelo a usar (padrão do config)
        
        Returns:
            Array numpy com embeddings ou None em caso de erro
        """
        if not textos:
            logger.warning("Lista de textos vazia")
            return None

        model = model or CLUSTERING_CONFIG["model"]
        embeddings: list = []
        batch_size = RATE_LIMIT_CONFIG["embedding_batch_size"]

        logger.info("Gerando embeddings para %d textos...", len(textos))

        for i in tqdm(range(0, len(textos), batch_size), desc="Gerando embeddings"):
            batch = textos[i:i + batch_size]
            try:
                response = self.client.embeddings.create(model=model, input=batch)
                batch_embeddings = [item.embedding for item in response.data]
                embeddings.extend(batch_embeddings)
                if i + batch_size < len(textos):
                    time.sleep(RATE_LIMIT_CONFIG["default_sleep"])
            except Exception as e:
                logger.error("Erro ao gerar embeddings para batch %d: %s", i, e)
                time.sleep(RATE_LIMIT_CONFIG["error_sleep"])
                continue

        if not embeddings:
            logger.error("Nenhum embedding foi gerado com sucesso")
            return None

        logger.info("Gerados %d embeddings com sucesso", len(embeddings))
        return np.array(embeddings)
    
    def generate_single_embedding(self, texto: str, 
                                 model: str = None) -> Optional[List[float]]:
        """Gera embedding para um único texto."""
        model = model or CLUSTERING_CONFIG["model"]
        
        try:
            response = self.client.embeddings.create(
                model=model,
                input=texto
            )
            return response.data[0].embedding
        except Exception as e:
            logger.error("Erro ao gerar embedding: %s", e)
            return None
        
    
    def get_chat_completion(self, prompt: str, model: str = None) -> Optional[str]:
        """Gera uma conclusão de chat para um determinado prompt."""
        model = model or LLM_CONFIG.get("model", "gpt-4o-mini")
        
        try:
            response = self.client.chat.completions.create(
                model=model,
                messages=[{"role": "user", "content": prompt}],
                temperature=LLM_CONFIG.get("temperature", 0.2),
            )
            content = response.choices[0].message.content
            return content.strip().replace('"', '') if content else None
        except Exception as e:
            logger.error("Erro ao gerar nome do cluster: %s", e)
            return None
