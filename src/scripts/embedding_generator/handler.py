"""Handler para o subcomando generate_embeddings."""
import logging
from .generate_embeddings import run_embedding_generation


logger = logging.getLogger(__name__)

def handle_generate_embeddings(args):
    """Chama a lógica de geração de embeddings."""
    try:
        run_embedding_generation(output_dir=args.output_dir)
    except Exception as e:
        logger.critical(f"Ocorreu um erro inesperado na geração de embeddings: {e}", exc_info=True)
