r"""
Script de teste: busca de questões similares por proximidade de embeddings.

Suporta:

Entrada esperada: um arquivo JSON com uma lista de questões (ex.: output/exam_43_processed.json)
Cada questão deve conter o campo "Embedding" (lista de floats) para a busca offline.

Uso (PowerShell a partir de src/scripts):

(scripts) PS C:\\Users\\User\\dev\\project\\src\\scripts> uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --query "habeas corpus preso" --topk 5
(scripts) PS C:\\Users\\User\\dev\\project\\src\\scripts> uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5
(scripts) PS C:\Users\User\dev\project\src\scripts> uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5

"""
from __future__ import annotations
import argparse
import json
import math
from pathlib import Path
import sys
from typing import Any, Dict, List, Tuple, Optional

import numpy as np

# Garantir que o diretório pai (src/scripts) esteja no sys.path para importar 'utils'
sys.path.append(str(Path(__file__).resolve().parents[1]))

# Imports locais
from utils.openai_client import OpenAIClient
from utils.text_processing import preparar_texto_para_embedding


def load_questions(path: Path) -> List[Dict[str, Any]]:
    with open(path, "r", encoding="utf-8") as f:
        data = json.load(f)
    if isinstance(data, list):
        return data
    raise ValueError("Arquivo de dados deve ser uma lista de questões (JSON array)")


def ensure_matrix(questions: List[Dict[str, Any]]) -> np.ndarray:
    embs = []
    for q in questions:
        emb = q.get("Embedding")
        if not emb:
            raise ValueError("Questão sem 'Embedding'. Rode o gerador de embeddings antes.")
        embs.append(np.array(emb, dtype=np.float32))
    return np.stack(embs)


def cosine_similarity_matrix(vec: np.ndarray, mat: np.ndarray) -> np.ndarray:
    # Normaliza
    vec_n = vec / (np.linalg.norm(vec) + 1e-9)
    mat_n = mat / (np.linalg.norm(mat, axis=1, keepdims=True) + 1e-9)
    return mat_n @ vec_n


def topk_similar(sim: np.ndarray, k: int) -> List[int]:
    idx = np.argsort(-sim)  # maiores primeiro
    return idx[:k].tolist()


def pretty_print(questions: List[Dict[str, Any]], indices: List[int], scores: np.ndarray) -> None:
    for rank, i in enumerate(indices, start=1):
        q = questions[i]
        qnum = q.get("QuestionNumber", i + 1)
        area = q.get("AreaId") or q.get("AreaDoDireito")
        stmt = (q.get("Statement") or "").strip().replace("\n", " ")
        stmt_short = (stmt[:180] + "…") if len(stmt) > 180 else stmt
        print(f"#{rank}  (score={scores[i]:.4f})  Q{qnum}  Area={area}  {stmt_short}")


def build_filter_mask(
    questions: List[Dict[str, Any]],
    area_id: Optional[int] = None,
    exam_id: Optional[int] = None,
) -> np.ndarray:
    n = len(questions)
    mask = np.ones(n, dtype=bool)
    if area_id is not None:
        for i, q in enumerate(questions):
            q_area = q.get("AreaId") or q.get("AreaDoDireito")
            if q_area != area_id:
                mask[i] = False
    if exam_id is not None:
        for i, q in enumerate(questions):
            if q.get("ExamId") != exam_id:
                mask[i] = False
    return mask


def search_by_query(
    questions: List[Dict[str, Any]],
    mat: np.ndarray,
    query: str,
    topk: int,
    area_id: Optional[int] = None,
    exam_id: Optional[int] = None,
) -> None:
    client = OpenAIClient()
    q_text = query.strip()
    q_emb = client.generate_single_embedding(q_text)
    if not q_emb:
        raise RuntimeError("Falha ao gerar embedding para a consulta.")
    q_vec = np.array(q_emb, dtype=np.float32)
    sim = cosine_similarity_matrix(q_vec, mat)
    # aplicar filtros
    filt = build_filter_mask(questions, area_id=area_id, exam_id=exam_id)
    sim_filtered = sim.copy()
    sim_filtered[~filt] = -math.inf
    idxs = topk_similar(sim_filtered, topk)
    pretty_print(questions, idxs, sim_filtered)


def search_by_seed(
    questions: List[Dict[str, Any]],
    mat: np.ndarray,
    seed: int,
    topk: int,
    area_id: Optional[int] = None,
    exam_id: Optional[int] = None,
    same_area_seed: bool = False,
) -> None:
    # Seed é QuestionNumber (1-based) ou índice (1-based); vamos procurar por QuestionNumber primeiro
    seed_idx = None
    for i, q in enumerate(questions):
        if q.get("QuestionNumber") == seed:
            seed_idx = i
            break
    if seed_idx is None:
        # fallback: 1-based index
        if 1 <= seed <= len(questions):
            seed_idx = seed - 1
        else:
            raise ValueError("Seed inválido: não encontrado por QuestionNumber nem por índice 1-based.")

    q_vec = mat[seed_idx]
    sim = cosine_similarity_matrix(q_vec, mat)
    # filtros
    filt_area = area_id
    if same_area_seed and filt_area is None:
        # usa a área da seed
        filt_area = questions[seed_idx].get("AreaId") or questions[seed_idx].get("AreaDoDireito")

    filt = build_filter_mask(questions, area_id=filt_area, exam_id=exam_id)
    sim_masked = sim.copy()
    sim_masked[~filt] = -math.inf
    # Evitar o próprio na lista
    sim_masked[seed_idx] = -math.inf
    idxs = topk_similar(sim_masked, topk)
    print(f"Consulta por questão seed: Q{questions[seed_idx].get('QuestionNumber', seed_idx+1)}\n")
    pretty_print(questions, idxs, sim)


def main():
    parser = argparse.ArgumentParser(description="Busca similaridade de questões por embeddings")
    parser.add_argument("--data", required=True, help="Caminho do JSON com lista de questões embeddadas")
    g = parser.add_mutually_exclusive_group(required=True)
    g.add_argument("--query", help="Texto livre para consulta")
    g.add_argument("--seed", type=int, help="QuestionNumber ou índice 1-based da questão base")
    parser.add_argument("--topk", type=int, default=5, help="Qtde de vizinhos a retornar")
    parser.add_argument("--area", type=int, help="Filtra resultados por AreaId (ou AreaDoDireito)")
    parser.add_argument("--exam", type=int, help="Filtra resultados por ExamId")
    parser.add_argument("--same-area-seed", action="store_true", help="Restringe ao mesmo AreaId da seed (se --area não for informado)")
    args = parser.parse_args()

    data_path = Path(args.data)
    questions = load_questions(data_path)
    mat = ensure_matrix(questions)

    if args.query:
        search_by_query(questions, mat, args.query, args.topk, area_id=args.area, exam_id=args.exam)
    else:
        search_by_seed(questions, mat, args.seed, args.topk, area_id=args.area, exam_id=args.exam, same_area_seed=args.same_area_seed)


if __name__ == "__main__":
    main()
