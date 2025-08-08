import argparse
import logging
from pathlib import Path
from typing import List, Dict, Any, Optional

logger = logging.getLogger(__name__)

# Importação de PyMuPDF (fitz) adiada para evitar avisos depreciação de SWIG ao importar o módulo.
# Também respeita monkeypatch nos testes: se 'fitz' existir em globals(), será usado.
def _get_fitz_module():
    mod_fitz = globals().get('fitz')
    if mod_fitz is not None:
        return mod_fitz
    try:
        import fitz as _fitz  # type: ignore
        return _fitz
    except ImportError:
        logger.warning("PyMuPDF (fitz) não encontrado. A extração de PDF pode ter qualidade inferior.")
        return None

try:
    # Importa funções puras para isolamento da lógica
    from .core import (
        extract_and_clean_pdf,
        structure_questions_from_text,
        apply_answer_key,
        save_processed_questions,
    )
    CORE_AVAILABLE = True
except Exception as e:
    CORE_AVAILABLE = False
    logger.error("Falha ao carregar módulos de extração/classificação: %s", e)


class ExamExtractor:
    def __init__(self, exam_id: int, pdf_path: str, answer_key_path: str):
        self.exam_id = exam_id
        self.pdf_path = Path(pdf_path)
        self.answer_key_path = Path(answer_key_path)
        self.questions: List[Dict[str, Any]] = []

        if not self.pdf_path.is_file():
            raise FileNotFoundError(f"Arquivo PDF não encontrado: {self.pdf_path}")
        if not self.answer_key_path.is_file():
            raise FileNotFoundError(f"Arquivo de gabarito não encontrado: {self.answer_key_path}")

    def run_pipeline(self) -> Path:
        """Executa o pipeline de extração e salva JSON no diretório output."""
        logger.info("Iniciando extração para o Exame ID: %s", self.exam_id)
        clean_text = self._extract_and_clean_pdf()
        if not clean_text:
            raise RuntimeError("Falha na extração do PDF")

        self._structure_questions_from_text(clean_text)
        if not self.questions:
            raise RuntimeError("Nenhuma questão estruturada a partir do PDF")

        self._apply_answer_key()

        # Classificação é opcional; se módulo não estiver disponível, seguimos sem
        self._classify_questions()

        return self._save_processed_questions()

    def _extract_and_clean_pdf(self) -> Optional[str]:
        logger.info("Extraindo texto de %s...", self.pdf_path.name)
        fz = _get_fitz_module()
        if not CORE_AVAILABLE:
            raise RuntimeError("Módulos core indisponíveis para extração.")
        return extract_and_clean_pdf(self.pdf_path, fz)

    def _structure_questions_from_text(self, text: str):
        if not CORE_AVAILABLE:
            raise RuntimeError("Módulos core indisponíveis para estruturação.")
        for q in structure_questions_from_text(text):
            # Injeta ExamId aqui para manter compatibilidade do pipeline
            q["ExamId"] = self.exam_id
            self.questions.append(q)

    def _apply_answer_key(self):
        if not CORE_AVAILABLE:
            raise RuntimeError("Módulos core indisponíveis para gabarito.")
        apply_answer_key(self.questions, self.answer_key_path)

    def _classify_questions(self):
        try:
            from .classificar_questoes import classify_questions  # local import para evitar erros estáticos
            classify_questions(self.questions)
        except Exception as e:
            logger.warning("Classificação não realizado: %s", e)

    def _save_processed_questions(self) -> Path:
        if not CORE_AVAILABLE:
            raise RuntimeError("Módulos core indisponíveis para salvar JSON.")
        return save_processed_questions(self.questions, self.exam_id)


def handle_extract_questions(args: argparse.Namespace):
    """Handler para o comando de extração de questões (sem DB)."""
    try:
        extractor = ExamExtractor(
            exam_id=args.exam_id,
            pdf_path=args.pdf_path,
            answer_key_path=args.answer_key
        )
        extractor.run_pipeline()
    except (FileNotFoundError, ImportError) as e:
        logger.error(e)
    except Exception as e:
        logger.critical("Erro inesperado: %s", e, exc_info=True)
