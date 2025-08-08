from extract_questions.handler import ExamExtractor
import json

class DummyPDF:
    def __init__(self, text):
        self._text = text
    def __enter__(self):
        return self
    def __exit__(self, exc_type, exc, tb):
        pass
    def close(self):
        pass
    def __iter__(self):
        return iter([self])
    def get_text(self):
        return self._text


def test_extract_and_save(monkeypatch, tmp_path):
    # Arrange: fake files
    pdf_path = tmp_path / "exam.pdf"
    key_path = tmp_path / "gabarito.txt"
    pdf_path.write_text("1 Enunciado (A) A (B) B (C) C (D) D", encoding="utf-8")
    key_path.write_text("1: A\n", encoding="utf-8")

    # Monkeypatch fitz.open
    class FitxModule:
        def open(self, *_):
            class Page:
                def get_text(self):
                    return pdf_path.read_text(encoding="utf-8")
            class Doc:
                def __iter__(self):
                    return iter([Page()])
                def close(self):
                    return None
            return Doc()

    import extract_questions.handler as mod
    monkeypatch.setitem(mod.__dict__, 'fitz', FitxModule())
    monkeypatch.setitem(mod.__dict__, 'PYMUPDF_AVAILABLE', True)

    # Act
    extractor = ExamExtractor(43, str(pdf_path), str(key_path))
    out_path = extractor.run_pipeline()

    # Assert
    assert out_path.exists()
    data = json.loads(out_path.read_text(encoding="utf-8"))
    assert isinstance(data, list)
    assert data[0]["ExamId"] == 43
    assert data[0]["CorrectAnswer"] == "A"
