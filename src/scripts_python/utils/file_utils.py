"""Utilitários para manipulação de arquivos."""

import json
import logging
from pathlib import Path
from typing import Dict, List, Any, Optional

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
    """Carrega todas as questões de um diretório."""
    questoes_dados = {}
    
    if not questoes_dir.exists():
        raise FileNotFoundError(f"Diretório '{questoes_dir}' não encontrado.")
    
    # Filtrar apenas arquivos JSON, excluindo metadados e relatórios
    json_files = [
        arquivo for arquivo in questoes_dir.glob("*.json")
        if not arquivo.name.startswith(('exam_metadata', 'relatorio_'))
    ]
    
    logger.info(f"Encontrados {len(json_files)} arquivos JSON")
    
    for arquivo in sorted(json_files):
        dados = load_json(arquivo)
        if dados:
            questoes_dados[arquivo.name] = dados
        else:
            logger.warning(f"Arquivo ignorado: {arquivo}")
    
    logger.info(f"Carregadas {len(questoes_dados)} questões válidas")
    return questoes_dados

def ensure_directory(path: Path) -> None:
    """Garante que o diretório existe."""
    path.mkdir(parents=True, exist_ok=True)
