# Scripts CLI

Comandos atualizados (pipeline separado):

- Extrair e classificar questões (gera JSON em output/):
  uv run python main.py extract_questions 43 C:/Users/User/dev/project/src/scripts/43BRANCA.pdf C:/Users/User/dev/project/src/scripts/gabarito.txt

- Inserir questões no banco a partir do JSON:
  uv run python main.py insert_questions ./output/exam_43_processed.json



  uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5 --same-area-seed
uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5 --area 11
uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --query "habeas corpus preso" --topk 5 --exam 43


uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --query "habeas corpus preso" --topk 5

uv run ./teste/similaridade.py --data ./output/exam_43_processed.json --seed 12 --topk 5

## Clusterização + Rotulagem (novo)

Para rodar K-Means em todas as questões (sem filtrar por área), rotular clusters via LLM e salvar `ClusterId`/`ClusterTags` no JSON:

```powershell
uv run python main.py cluster_questions --output-dir ./output --n-clusters 50 --sample-size 4 --include-answers
```

Resultado: `output/clustered_questions.json` com as questões contendo `ClusterId` e `ClusterTags`.
