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

# Configurações de banco de dados
DATABASE_CONFIG = {
    "server": os.getenv("DB_SERVER", "localhost,1433"),
    "database": os.getenv("DB_DATABASE", "jwt-store"),
    "user": os.getenv("DB_USER", "sa"),
    "password": os.getenv("DB_PASSWORD"),
    "trusted_connection": os.getenv("DB_TRUSTED_CONNECTION", "False"),
    "trust_server_certificate": os.getenv("DB_TRUST_SERVER_CERTIFICATE", "True")
}

def get_connection_string():
    """Retorna a string de conexão do banco de dados com fallback para diferentes drivers."""
    import pyodbc
    available_drivers = [d for d in pyodbc.drivers() if 'SQL Server' in d]
    
    if not available_drivers:
        print("❌ Nenhum driver ODBC do SQL Server encontrado!")
        print("📦 Para instalar o driver ODBC, baixe de:")
        print("https://docs.microsoft.com/en-us/sql/connect/odbc/download-odbc-driver-for-sql-server")
        raise Exception("Driver ODBC do SQL Server não encontrado")
    
    # Usa o primeiro driver disponível
    driver = available_drivers[0]
    print(f"🔧 Usando driver ODBC: {driver}")
    
    # Remove aspas da senha se existirem
    password = DATABASE_CONFIG['password']
    if password and password.startswith('"') and password.endswith('"'):
        password = password[1:-1]
    
    # Configuração mais robusta para diferentes drivers
    if "ODBC Driver" in driver and ("17" in driver or "18" in driver):
        # Para drivers mais novos
        connection_string = (
            f"DRIVER={{{driver}}};"
            f"SERVER={DATABASE_CONFIG['server']};"
            f"DATABASE={DATABASE_CONFIG['database']};"
            f"UID={DATABASE_CONFIG['user']};"
            f"PWD={password};"
            f"TrustServerCertificate=yes;"
            f"Encrypt=optional;"
        )
    else:
        # Para drivers mais antigos (SQL Server Native Client, etc.)
        connection_string = (
            f"DRIVER={{{driver}}};"
            f"SERVER={DATABASE_CONFIG['server']};"
            f"DATABASE={DATABASE_CONFIG['database']};"
            f"UID={DATABASE_CONFIG['user']};"
            f"PWD=1q2w3e4r@#$"
        )
    
    return connection_string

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

# Mapeamento de IDs das áreas do direito para GUIDs do banco de dados
AREAS_DIREITO_GUIDS = {
    1: "0b4f979a-9ce0-4a9b-9535-759e138c88e2",
    2: "73039fbc-e490-490f-a5ff-68c17ed9a15d",
    3: "32652cc9-341b-4afe-a4e5-b345c4cf3ffc",
    4: "796ee0dd-423d-4f48-9233-ca152ebaea5f",
    5: "edb3c031-8e31-4a01-9e41-5e35d640241d",
    6: "084f233a-5da2-49a3-b221-01ddb80fe6de",
    7: "e6a442e5-2544-4e74-a89b-e9a221eff084",
    8: "88cf8e75-15b8-48b1-b96c-525bf8a3dbfd",
    9: "5451c45e-0e7f-40d5-99cf-847edf12fd8f",
    10: "a026d659-893a-44c5-86f2-3e817fb1460e",
    11: "fb207dcb-6e40-4124-a665-7c116eb6c090",
    12: "e15dfd75-8851-4664-b182-b054ff20f742",
    13: "d04aa11b-13db-47e9-b7a5-cc035927850c",
    14: "4f1bf6a2-6c37-4a61-be4e-619ce4ad14aa",
    15: "f14b5314-9e9a-4eb5-92a6-62adf4e9c397",
    16: "4a5528a1-88ab-4f98-aea1-64c2960a23d8",
    17: "a8c2f23a-4047-4d4a-ae93-4ee67618bffa",
    18: "5ddee756-88c1-4ad2-8595-daf0fbf32412",
    19: "5e72543e-9e5f-44b3-8f1c-b66461da247f",
    20: "311c5836-8d4f-4ea5-8c25-e4ca43602503"
}

# Configurações de rate limiting
RATE_LIMIT_CONFIG = {
    "default_sleep": 1,
    "error_sleep": 5,
    "embedding_batch_size": 10
}
