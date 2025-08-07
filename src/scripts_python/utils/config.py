"""Configurações centralizadas e constantes do projeto."""

import os
from pathlib import Path
from dotenv import load_dotenv

# Carregar variáveis de ambiente
load_dotenv()

# Configurações de diretórios
BASE_DIR = Path(__file__).parent.parent
QUESTOES_DIR = BASE_DIR / "questoes_json"
OUTPUT_DIR = BASE_DIR / "output"

# Configurações de API
OPENAI_API_KEY = os.getenv("OPENAI_API_KEY")

# Configurações de clustering
CLUSTERING_CONFIG = {
    "model": "text-embedding-3-large",
    "n_clusters": 50,
    "random_state": 42,
    "n_init": 10
}

# Configurações de LLM
LLM_CONFIG = {
    "model": "gpt-4o-mini",
    "temperature": 0,
    "classification_model": "gpt-4o-mini"
}

# Mapeamento de áreas do direito
AREAS_DIREITO = {
    1: "DIREITO_ADMINISTRATIVO",
    2: "DIREITO_AMBIENTAL", 
    3: "DIREITO_CIVIL",
    4: "DIREITO_CONSTITUCIONAL",
    5: "DIREITO_DA_CRIANCA_E_DO_ADOLESCENTE",
    6: "DIREITO_DO_CONSUMIDOR",
    7: "DIREITO_DO_TRABALHO",
    8: "DIREITO_EMPRESARIAL",
    9: "DIREITO_INTERNACIONAL",
    10: "DIREITO_TRIBUTARIO",
    11: "DIREITO_PENAL",
    12: "DIREITOS_HUMANOS",
    13: "ETICA",
    14: "FILOSOFIA_DO_DIREITO",
    15: "PROCESSO_CIVIL",
    16: "PROCESSO_DO_TRABALHO",
    17: "PROCESSO_PENAL",
    18: "DIREITO_FINANCEIRO",
    19: "DIREITO_ELEITORAL",
    20: "DIREITO_PREVIDENCIARIO"
}

# Configurações de rate limiting
RATE_LIMIT_CONFIG = {
    "default_sleep": 1,
    "error_sleep": 5,
    "embedding_batch_size": 10
}
