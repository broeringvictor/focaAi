"""Handler para o subcomando cluster_questions."""
import argparse
import logging
from pathlib import Path

from utils.config import OUTPUT_DIR
from cluster_questions.pipeline import run_cluster_pipeline

logger = logging.getLogger(__name__)


def handle_cluster_questions(args: argparse.Namespace):
    """Executa K-Means no dataset completo, rotula clusters e persiste ClusterId/ClusterTags."""
    try:
        output_dir = Path(args.output_dir) if args.output_dir else OUTPUT_DIR
        include_answers = bool(args.include_answers)
        n_clusters = args.n_clusters
        sample_size = args.sample_size
        overwrite = bool(args.overwrite)

        logger.info(
            "Iniciando clusterização: output_dir=%s, include_answers=%s, n_clusters=%s, sample_size=%s, overwrite=%s",
            output_dir, include_answers, n_clusters, sample_size, overwrite
        )
        run_cluster_pipeline(
            output_dir=output_dir,
            include_answers=include_answers,
            n_clusters=n_clusters,
            sample_size=sample_size,
            overwrite=overwrite,
            persist_db=args.persist_db,
            auto_k=args.auto_k,
            k_min=args.k_min,
            k_max=args.k_max,
        )
    except Exception as e:
        logger.critical("Erro inesperado no cluster_questions: %s", e, exc_info=True)
