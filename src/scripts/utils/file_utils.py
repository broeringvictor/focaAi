"""Utilitários para manipulação de arquivos."""

import json
import logging
from pathlib import Path
from typing import Dict, List, Any, Optional, Union

logger = logging.getLogger(__name__)

def load_json(file_path: Path) -> Optional[Dict[str, Any]]:
    """Carrega um arquivo JSON com tratamento de erro."""
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            return json.load(f)
    except (FileNotFoundError, json.JSONDecodeError) as e:
        logger.error(f"Erro ao carregar {file_path}: {e}")
        return None

def save_json(data: Any, file_path: Path, indent: int = 2) -> bool:
    """Salva dados em arquivo JSON com tratamento de erro."""
    try:
        file_path.parent.mkdir(parents=True, exist_ok=True)
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, indent=indent, ensure_ascii=False)
        return True
    except Exception as e:
        logger.error(f"Erro ao salvar {file_path}: {e}")
        return False

def load_all_questions(questoes_dir: Path) -> Dict[str, Dict[str, Any]]:
    """Carrega questões de todos os JSONs do diretório.

    Aceita formatos:
      - Lista de questões (list[dict]) -> cada item tratado individualmente (nome_arquivo#idx)
      - Objeto com chave 'questions' contendo lista
      - Objeto de questão única (dict com Statement)
    """
    questoes_dados: Dict[str, Dict[str, Any]] = {}

    if not questoes_dir.exists():
        raise FileNotFoundError(f"Diretório '{questoes_dir}' não encontrado.")

    json_files = [
        arquivo for arquivo in questoes_dir.glob("*.json")
        if not arquivo.name.startswith(("exam_metadata", "relatorio_"))
    ]
    logger.info("Encontrados %d arquivos JSON", len(json_files))

    for arquivo in sorted(json_files):
        dados = load_json(arquivo)
        if not dados:
            logger.warning("Arquivo ignorado: %s", arquivo)
            continue
        if isinstance(dados, dict) and isinstance(dados.get("questions"), list):
            for idx, q in enumerate(dados["questions"]):
                if isinstance(q, dict) and q.get("Statement"):
                    questoes_dados[f"{arquivo.name}#{idx}"] = q
        elif isinstance(dados, list):
            for idx, q in enumerate(dados):
                if isinstance(q, dict) and q.get("Statement"):
                    questoes_dados[f"{arquivo.name}#{idx}"] = q
        elif isinstance(dados, dict) and dados.get("Statement"):
            questoes_dados[arquivo.name] = dados
        else:
            logger.warning("Formato não reconhecido em %s; ignorando.", arquivo.name)

    logger.info("Carregadas %d questões válidas", len(questoes_dados))
    return questoes_dados

def ensure_directory(path: Path) -> None:
    """Garante que o diretório existe."""
    path.mkdir(parents=True, exist_ok=True)
