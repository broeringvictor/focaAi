import json
from pathlib import Path
from types import SimpleNamespace

import numpy as np
import pytest

import cluster_questions.pipeline as pipeline


def _fake_embed_for_text(t: str) -> np.ndarray:
    txt = t.lower()
    penal = any(k in txt for k in ["habeas", "pena", "crime"])  # penal cluster
    if penal:
        return np.array([0.0, 0.0])
    # civil cluster
    return np.array([5.0, 5.0])


class FakeOpenAIClient:
    def generate_embeddings(self, textos, model=None):
        vecs = [_fake_embed_for_text(t) for t in textos]
        return np.vstack(vecs)

    def get_chat_completion(self, prompt: str, model: str = None):
        # Always return valid JSON list of tags
        return "[\"Tag A\", \"Tag B\"]"


def _make_question(statement: str) -> dict:
    return {
        "ExamId": 99,
        "Statement": statement,
        "AlternativeA": "A",
        "AlternativeB": "B",
        "AlternativeC": "C",
        "AlternativeD": "D",
        "CorrectAnswer": "A",
    }


@pytest.mark.parametrize("k", [2])
def test_run_cluster_pipeline_homogeneous_clusters(monkeypatch, tmp_path: Path, k: int):
    # Arrange: create a small dataset with two clear themes
    qs = [
        _make_question("Habeas corpus e prisão em flagrante"),
        _make_question("Dosimetria da pena no crime doloso"),
        _make_question("Teoria do crime e dolo"),
        _make_question("Contrato de compra e venda"),
        _make_question("Responsabilidade civil por dano moral"),
        _make_question("Posse e propriedade no direito civil"),
    ]
    data_path = tmp_path / "exam_small.json"
    data_path.write_text(json.dumps(qs, ensure_ascii=False), encoding="utf-8")

    # Monkeypatch: fake OpenAI client inside pipeline module
    monkeypatch.setattr(pipeline, "OpenAIClient", FakeOpenAIClient)

    # Act
    out_file = pipeline.run_cluster_pipeline(
        output_dir=tmp_path,
        include_answers=False,
        n_clusters=k,
        sample_size=2,
        overwrite=True,
        persist_db=False,
    )

    # Assert: file exists and has cluster annotations
    assert out_file.exists()
    out = json.loads(out_file.read_text(encoding="utf-8"))
    assert isinstance(out, list) and len(out) == len(qs)

    cluster_ids = [q.get("ClusterId") for q in out]
    assert all(isinstance(c, int) for c in cluster_ids)
    assert len(set(cluster_ids)) == k

    # Each question should carry ClusterTags list from LLM
    for q in out:
        tags = q.get("ClusterTags")
        assert isinstance(tags, list) and len(tags) >= 1

    # Quality check: clusters are homogeneous by theme (penal vs civil)
    def theme_of(q):
        s = q["Statement"].lower()
        return "penal" if any(w in s for w in ["habeas", "pena", "crime"]) else "civil"

    by_cluster = {}
    for q in out:
        by_cluster.setdefault(q["ClusterId"], set()).add(theme_of(q))

    # Expect each cluster contains a single theme
    assert all(len(themes) == 1 for themes in by_cluster.values())


def test_run_cluster_pipeline_auto_k(monkeypatch, tmp_path: Path):
    # Arrange similar dataset where k=2 is natural
    qs = [
        _make_question("Habeas corpus"),
        _make_question("Crime e pena"),
        _make_question("Teoria do crime"),
        _make_question("Contrato"),
        _make_question("Responsabilidade civil"),
        _make_question("Posse e propriedade"),
    ]
    (tmp_path / "exam2.json").write_text(json.dumps(qs, ensure_ascii=False), encoding="utf-8")
    monkeypatch.setattr(pipeline, "OpenAIClient", FakeOpenAIClient)

    # Act
    out_file = pipeline.run_cluster_pipeline(
        output_dir=tmp_path,
        include_answers=False,
        n_clusters=None,
        sample_size=2,
        overwrite=True,
        persist_db=False,
        auto_k=True,
        k_min=2,
        k_max=5,
    )

    # Assert: file exists and has cluster annotations
    assert out_file.exists()
    out = json.loads(out_file.read_text(encoding="utf-8"))
    ks = {q["ClusterId"] for q in out}
    assert len(ks) == 2  # deve escolher k=2
