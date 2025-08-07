"""Módulo para operações de clustering."""

import logging
from typing import Dict, List, Any, Tuple
import numpy as np
from sklearn.cluster import KMeans
from collections import Counter

from .config import CLUSTERING_CONFIG, AREAS_DIREITO
from .openai_client import OpenAIClient
from .text_processing import preparar_texto_para_embedding

logger = logging.getLogger(__name__)

class QuestionClusterer:
    """Classe para clustering de questões."""
    
    def __init__(self, include_answers: bool = False):
        self.client = OpenAIClient()
        self.include_answers = include_answers
    
    def cluster_questions(self, questoes_dados: Dict[str, Dict[str, Any]], 
                         n_clusters: int = None) -> Tuple[np.ndarray, List[str], List[str]]:
        """
        Realiza clustering das questões.
        
        Args:
            questoes_dados: Dicionário com dados das questões
            n_clusters: Número de clusters (padrão do config)
        
        Returns:
            Tuple com (cluster_labels, questoes_ids, textos_embeddings)
        """
        n_clusters = n_clusters or CLUSTERING_CONFIG["n_clusters"]
        
        # Preparar textos para embedding
        textos_questoes = []
        questoes_ids = []
        
        for questao_id, dados in questoes_dados.items():
            texto = preparar_texto_para_embedding(dados, self.include_answers)
            if texto.strip():
                textos_questoes.append(texto)
                questoes_ids.append(questao_id)
            else:
                logger.warning(f"Texto vazio para {questao_id}, ignorando")
        
        if not textos_questoes:
            raise ValueError("Nenhum texto válido encontrado para clustering")
        
        # Gerar embeddings
        embeddings = self.client.generate_embeddings(textos_questoes)
        if embeddings is None:
            raise RuntimeError("Falha ao gerar embeddings")
        
        # Aplicar clustering
        cluster_labels = self._apply_kmeans(embeddings, n_clusters)
        
        return cluster_labels, questoes_ids, textos_questoes
    
    def _apply_kmeans(self, embeddings: np.ndarray, n_clusters: int) -> np.ndarray:
        """Aplica K-Means clustering."""
        if len(embeddings) < n_clusters:
            n_clusters = max(1, len(embeddings) // 2)
            logger.warning(f"Reduzindo clusters para {n_clusters}")
        
        logger.info(f"Aplicando K-Means com {n_clusters} clusters")
        
        kmeans = KMeans(
            n_clusters=n_clusters,
            random_state=CLUSTERING_CONFIG["random_state"],
            n_init=CLUSTERING_CONFIG["n_init"]
        )
        
        return kmeans.fit_predict(embeddings)
    
    def generate_cluster_report(self, resultados: List[Dict[str, Any]]) -> None:
        """Gera relatório dos clusters."""
        cluster_labels = [r['cluster_id'] for r in resultados]
        cluster_counts = Counter(cluster_labels)
        total_questoes = len(resultados)
        
        logger.info("\n" + "="*80)
        logger.info("RELATÓRIO DE CLUSTERING")
        logger.info("="*80)
        logger.info(f"Total de questões: {total_questoes}")
        logger.info(f"Número de clusters: {len(cluster_counts)}")
        logger.info("-"*80)
        
        # Distribuição por cluster
        for cluster_id in sorted(cluster_counts.keys()):
            count = cluster_counts[cluster_id]
            percentage = (count / total_questoes) * 100
            logger.info(f"Cluster {cluster_id:2d}: {count:3d} questões ({percentage:5.1f}%)")
        
        # Distribuição por área do direito
        self._report_by_law_area(resultados)
    
    def _report_by_law_area(self, resultados: List[Dict[str, Any]]) -> None:
        """Gera relatório por área do direito."""
        logger.info("\n" + "-"*80)
        logger.info("DISTRIBUIÇÃO POR ÁREA DO DIREITO:")
        logger.info("-"*80)
        
        cluster_areas = {}
        for resultado in resultados:
            cluster_id = resultado['cluster_id']
            area = resultado['dados_originais'].get('AreaDoDireito', 'Não classificado')
            
            if cluster_id not in cluster_areas:
                cluster_areas[cluster_id] = Counter()
            cluster_areas[cluster_id][area] += 1
        
        for cluster_id in sorted(cluster_areas.keys()):
            areas = cluster_areas[cluster_id]
            # Converter IDs para nomes
            areas_nomes = {AREAS_DIREITO.get(k, f"ID_{k}"): v 
                          for k, v in areas.items()}
            logger.info(f"Cluster {cluster_id}: {dict(areas_nomes)}")
