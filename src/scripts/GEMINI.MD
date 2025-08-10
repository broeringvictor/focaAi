# Guia: OpenAI + uv + Estratégia de Embeddings e Similaridade

Este guia mostra como usar uv para instalar/rodar as dependências, configurar OpenAI, editar prompts e aplicar a estratégia recomendada de Embeddings + Busca por Similaridade no projeto.

---

## Status atual do projeto

- Extração de questões: concluída e desacoplada. O handler apenas orquestra; a lógica fica em `extract_questions/core.py` e `extract_questions/classificar_questoes.py`.
- Inserção no banco: implementada em `insert_questions/handler.py` com verificação de duplicatas e batch.
- Geração de embeddings: disponível via `embedding_generator/handler.py` e `utils/openai_client.py`.
- Classificação por área: isolada e opcional via `utils/clustering.QuestionClassifier`.
- Testes automatizados: `tests/test_extract_handler.py` e `tests/test_insert_handler.py`.

Próximo passo: criação e rotulagem de clusters (K‑Means) e persistência de `ClusterId`/tags.

---

## Estrutura de pastas

- `main.py` — CLI com subcomandos (`extract_questions`, `insert_questions`, `generate_embeddings`).
- `GEMINI.MD` — Guia técnico do projeto (este arquivo).
- `README.md` — Resumo do repositório.
- `pyproject.toml` / `uv.lock` — Dependências e lock do `uv`.
- `pytest.ini` — Configuração Pytest.

- `arquivos/` — PDFs, gabaritos e snapshots/migrações C# de referência do schema.

- `extract_questions/`
	- `handler.py` — Orquestra o fluxo de extração; não contém lógica pesada.
	- `core.py` — Extrair/limpar texto, estruturar questões, aplicar gabarito, salvar JSON.
	- `classificar_questoes.py` — Classifica questões (AreaId) usando `utils/clustering.QuestionClassifier`.
	- `adicionar_exam_id.py` — Utilitário para atualizar `ExamId` em JSONs.

- `insert_questions/`
	- `handler.py` — Lê JSON processado e insere no SQL Server evitando duplicatas.

- `insert_questions_v2/` — Versões alternativas/experimentos de inserção.

- `embedding_generator/`
	- `handler.py` — Entrada CLI para geração de embeddings.
	- `generate_embeddings.py` — Implementação da geração e gravação.

- `utils/`
	- `config.py` — Configs (DB, modelos, chaves) lidas do `.env`.
	- `openai_client.py` — Cliente OpenAI (embeddings e chat).
	- `text_processing.py` — Preparação de textos para embeddings/LLM.
	- `clustering.py` — Classificação por LLM e utilidades de clustering.
	- `file_utils.py` — I/O auxiliar.

- `tests/` — Testes para extração e inserção.
- `output/` — JSONs processados (entrada para inserção/embeddings).
- `teste/` — POCs/explorações (fora do pipeline principal).

---

## Próximo passo: criação dos clusters

Objetivo: agrupar questões semelhantes e rotular cada grupo com 2–3 tags úteis.

Plano:
- K‑Means sobre embeddings (base em `utils/clustering.py`).
- Amostrar 3–5 questões por cluster, chamar `OpenAIClient.get_chat_completion` e gerar tags curtas.
- Persistir `ClusterId` e `ClusterTags` no JSON e/ou banco.
- Expor consultas filtrando por cluster/tags e similaridade.

Notas:
- Embeddings preferenciais: `text-embedding-3-small` para custo baixo (ajuste em `utils/config.py`).
- Execução offline/periodicamente; custo operacional baixo.

## Pré‑requisitos

- Python 3.11+ (uv instala/gerencia dependências via pyproject/uv.lock)
- Conta/Chave da OpenAI (variável de ambiente)
- SQL Server (local ou remoto). Para inserção via Python, instale o driver ODBC da Microsoft (17/18)

---

## Setup rápido com uv (Windows PowerShell)

1. Sincronize dependências do projeto (respeita `uv.lock`):

```powershell
uv sync
```

1. Se precisar adicionar pacotes (opcional – já há vários no projeto):

```powershell
uv add openai python-dotenv numpy scikit-learn tqdm pymupdf pyodbc
```

2. Crie um arquivo `.env` na raiz do projeto com as chaves/DB (veja abaixo).

3. Execute scripts com uv:

```powershell
uv run main.py insert_questions 43 Arquivos/43BRANCA.pdf Arquivos/gabarito.txt --insert-db
```

Observações:

- Se aparecer erro de driver ODBC, instale “ODBC Driver 17/18 for SQL Server” (Windows) e reinicie o terminal.
- Logs e modelos são configurados em `utils/config.py`.

---

## Variáveis de ambiente (.env)

Crie um `.env` com, por exemplo:

```env
OPENAI_API_KEY=sk-...sua_chave...

# Banco de dados (SQL Server)
DB_SERVER=localhost,1433
DB_DATABASE=jwt-store
DB_USER=sa
DB_PASSWORD="SuaSenhaForte!"
DB_TRUSTED_CONNECTION=False
DB_TRUST_SERVER_CERTIFICATE=True
```

O código já lê essas variáveis em `utils/config.py` (função `get_connection_string`).

---

## Onde editar prompts e modelos

- Prompt de classificação usado no pipeline (quando roda `main.py insert_questions ...`):
	- Arquivo: `utils/clustering.py`
	- Método: `QuestionClassifier.classify_question_area`
	- Prompt: f-string que inicia com “Analise a seguinte questão de múltipla escolha…”.

- Classificador LangChain opcional (script dedicado):
	- Arquivo: `insert_questions/classificar_questoes.py`
	- Método: `QuestionClassifier._create_langchain_chain`
	- Prompt: variável `system_prompt` e a mensagem `human`.

- Modelos e custos (trocar embedding/chat):
	- Arquivo: `utils/config.py`
	- Chaves: `CLUSTERING_CONFIG["model"]` (embeddings), `LLM_CONFIG` (chat/classificação)
	- Padrão atual de embeddings: `text-embedding-3-large`. Para baratear, troque para `text-embedding-3-small`.

---

## Estratégia Recomendada: Embeddings + Similaridade

Pense em cada questão como um ponto num “mapa semântico”. Embeddings transformam textos em vetores; questões de temas próximos ficam perto; temas diferentes ficam longe. A busca por similaridade encontra os k vizinhos mais próximos (k-NN) nesse espaço vetorial.

### Passo 1 — Geração de Embeddings (Offline)

Execute periodicamente (base histórica + novos lotes):

- Ler as questões do banco (ou JSONs existentes).
- Montar o texto da questão (enunciado + alternativas, conforme `utils/text_processing.py`).
- Gerar embeddings com `utils/openai_client.py` (método `generate_embeddings`).
- Salvar o vetor por questão no banco (coluna dedicada) ou em arquivos indexados.

Notas:

- Para custo baixo, use `text-embedding-3-small` (OpenAI). No config atual está `text-embedding-3-large`; ajuste em `utils/config.py` se desejar.
- Use batch (já suportado pelo cliente) e respeite rate limit (config em `RATE_LIMIT_CONFIG`).

### Passo 2 — Armazenamento e Indexação

Como o projeto usa SQL Server, você tem três caminhos práticos:

1. Azure SQL / SQL Server com suporte a vetores
	- Em versões/editions com tipo vetorial (Azure SQL, releases recentes), armazene como VECTOR e use funções nativas (ex.: produto interno/cosseno) para ANN/kNN.
	- Prós: tudo no mesmo banco, consultas T‑SQL simples.
	- Contras: pode depender de versão/edição específica.

2. SQL Server “clássico” + similaridade no app
	 - Armazene o embedding como NVARCHAR(MAX) (JSON) ou VARBINARY(MAX).
		 - Na busca, aplique pré-filtros (ExameId, matéria, etc.), carregue alguns milhares de candidatos, calcule similaridade em Python/Numpy e retorne os top‑k IDs.
		 - Opcional: manter um índice em memória (FAISS ou Annoy) em um serviço Python para respostas em milissegundos.

3. Banco Vetorial dedicado (Qdrant/Chroma/Pinecone)
	- Prós: ANN rápido, escalável, operações de vetor nativas.
	- Contras: novo componente na arquitetura.

### Passo 3 — Funcionalidades no Site/API

- Ver questões semelhantes
	1. Pegue o embedding já salvo da questão corrente.
	2. Rode uma consulta k‑NN (no DB ou serviço vetorial).
	3. Retorne IDs/títulos para exibir ao usuário. Custo de IA: zero (online).

- Listar por assunto / Gerar tags (híbrido e econômico)
	1. Clusterização offline (K‑Means) sobre embeddings (`utils/clustering.py`).
	2. “Nomear” cada cluster usando LLM em poucas amostras (5 questões/cluster) via `OpenAIClient.get_chat_completion`.
	3. Salvar as tags do cluster; propagar para as questões do grupo.

Exemplo de prompt para rotular clusters (documentação):

> “Com base nestas 5 questões da OAB, gere 3 tags curtas e precisas que descrevam o tópico principal em comum entre elas. Ex.: ‘Dosimetria da Pena’, ‘Crimes Contra a Vida’, ‘Teoria do Crime’. Responda apenas com uma lista JSON de strings.”

Vantagens:

- Custo baixíssimo (embeddings baratos 1x por questão; poucas chamadas caras para rotular clusters).
- Busca rápida (ANN no DB/serviço vetorial).
- Qualidade alta (similaridade + tags por cluster).
- Escalável a milhões de questões.

---

## Como rodar os scripts deste projeto

- Pipeline de processamento e (opcional) inserção no banco:

```powershell
uv run main.py insert_questions <EXAM_ID> <caminho_pdf> <caminho_gabarito> --insert-db
# Exemplo real:
uv run main.py insert_questions 43 Arquivos/43BRANCA.pdf Arquivos/gabarito.txt --insert-db
```

Saída JSON é salva em `output/` (config em `utils/config.py`). Inserção no DB requer `pyodbc` + Driver ODBC do SQL Server.

---

## Dicas de Arquitetura e Código

- Centralize execução no `main.py` (CLI simples por subcomando).
- Configure credenciais e modelos em `utils/config.py` + `.env`.
- Reutilize `utils/openai_client.py` para embeddings e chats.
- Siga princípios SOLID e mantenha responsabilidades separadas (extração, estruturação, classificação, persistência).

### Atenção antes de mexer no banco de dados

- Se houver qualquer dúvida sobre o schema do banco, sempre verifique antes as migrations do Identity localizadas em `arquivos/**/*.cs`. Esses arquivos definem a estrutura esperada (tabelas/colunas/tipos/relacionamentos) e devem orientar qualquer alteração ou inserção realizada pelos scripts.
