# Scripts CLI

Pipeline para: extrair questões de provas OAB, gerar embeddings, clusterizar, rotular e inserir em banco sem dependência rígida de Subjects. O insert agora é dinâmico: detecta colunas reais da tabela `Question` (ex: `SubjectsId`, `AreaId`, `ClusterId`, `ExamId`) e monta o INSERT conforme existência.

## Requisitos

- Python 3.13+ (gerenciado pelo `uv`)
- Variáveis de ambiente / .env com string de conexão (`get_connection_string`)
- Banco com tabela `Question` e, opcionalmente, `Subjects`, `TopicCluster` etc.

## Passo a Passo

### 1. Extrair questões

```powershell
uv run python main.py extract_questions 43 ./43BRANCA.pdf ./gabarito.txt
```
Gera `output/exam_43_processed.json` (lista de questões).

### 2. Gerar embeddings (opcional se pipeline futuro cuidar disso)

```powershell
uv run python main.py generate_embeddings ./output
```
Adiciona campo `Embedding` às questões.

### 3. Clusterizar + rotular (LLM)

```powershell
uv run python main.py cluster_questions --output-dir ./output --auto-k --k-min 2 --k-max 60 --sample-size 4 --include-answers --overwrite
```
Cria `output/clustered_questions.json` com `ClusterId` e `ClusterTags`.

Para forçar k fixo:

```powershell
uv run python main.py cluster_questions --output-dir ./output --n-clusters 50 --sample-size 4 --include-answers --overwrite
```

### 4. Inserir questões no banco
Se você quiser inserir direto do JSON de extração:

```powershell
uv run python main.py insert_questions ./output/exam_43_processed.json
```
Ou após clusterização (se manter formato lista):

```powershell
uv run python main.py insert_questions ./output/clustered_questions.json
```

O script:

1. Lê colunas reais da tabela `Question`.
2. Carrega todos os arquivos `.json` em um diretório (modo batch em `insert_questions.main`) OU um arquivo específico via handler.
3. Evita duplicatas comparando `Statement`.
4. Usa `SubjectsId` só se a coluna existir E houver mapping; caso contrário ignora e ainda insere se a coluna não existir.
5. Inclui dinamicamente `AreaId`, `ClusterId`, `ExamId` se as colunas existirem.

### 5. Persistir clusters no DB

Opcional (WIP). Ao usar `--persist-db` no futuro, atualizará/ inserirá `TopicCluster` e vinculará `TopicClusterId` / vetor em `Question`.

## Busca de Similaridade Offline
Pré-requisito: JSON com campo `Embedding`.

```powershell
uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --query "habeas corpus preso" --topk 5
uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5 --same-area-seed
uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5 --area 11
```

## Rodar Testes

```powershell
uv run pytest -q
```
Inclui testes para:
- Extração (`test_extract_handler`)
- Cluster pipeline (`test_cluster_pipeline`)
- Insert dinâmico (`test_insert_dynamic`)
- Handler de insert clássico (`test_insert_handler`)

## Notas sobre o Insert Dinâmico

- Se `SubjectsId` existir mas não houver mapping válido para uma questão, ela é ignorada (mantendo integridade referencial).
- Se a tabela não tiver `SubjectsId`, nenhuma questão é descartada por falta de subjects.
- `AreaId` e `ClusterId` são opcionais e usados apenas se existirem como colunas.

## Estrutura de Campos Esperados por Questão
Campo mínimo obrigatório: `Statement`, alternativas A–D, `CorrectAnswer` (A–D). Campos adicionais opcionais: `AreaDoDireito`/`AreaId`, `ClusterId`, `ExamId`, `Embedding`.

## Erros Comuns
- Sem tabela `Subjects`: log informativo, segue normalmente.
- Duplicata de enunciado: questão ignorada, não falha.
- Falha de LLM: cluster ainda gera mas possivelmente com lista vazia de tags.

## Próximos Passos Sugeridos

- Implementar persistência automática de clusters (`--persist-db`).
- Adicionar caching de embeddings.
- Criar endpoint/service para busca sem rodar script manual.

---
Manutenção: Atualizado para inserir clusters sem depender de Subjects (Agosto/2025).
