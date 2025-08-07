"""Cliente OpenAI unificado para embeddings e chat."""

import logging
import time
from typing import List, Optional
import numpy as np
from openai import OpenAI
from tqdm import tqdm

from .config import OPENAI_API_KEY, CLUSTERING_CONFIG, RATE_LIMIT_CONFIG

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
        embeddings = []
        batch_size = RATE_LIMIT_CONFIG["embedding_batch_size"]
        
        logger.info(f"Gerando embeddings para {len(textos)} textos...")
        
        for i in tqdm(range(0, len(textos), batch_size), desc="Gerando embeddings"):
            batch = textos[i:i + batch_size]
            
            try:
                response = self.client.embeddings.create(
                    model=model,
                    input=batch
                )
                
                batch_embeddings = [item.embedding for item in response.data]
                embeddings.extend(batch_embeddings)
                
                # Rate limiting
                if i + batch_size < len(textos):
                    time.sleep(RATE_LIMIT_CONFIG["default_sleep"])
                    
            except Exception as e:
                logger.error(f"Erro ao gerar embeddings para batch {i}: {e}")
                time.sleep(RATE_LIMIT_CONFIG["error_sleep"])
                continue
        
        if len(embeddings) == 0:
            logger.error("Nenhum embedding foi gerado com sucesso")
            return None
        
        logger.info(f"Gerados {len(embeddings)} embeddings com sucesso")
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
            logger.error(f"Erro ao gerar embedding: {e}")
            return None
