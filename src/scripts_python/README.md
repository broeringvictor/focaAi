# 1. Extrair questões do arquivo de texto
python main.py exame_oab_2024.txt -o questoes_2024

# 2. Classificar questões por área do direito  
python classificar_questoes.py

# 3. Analisar resultados (se houver dados de clustering)
python analisar_tags_clusters.py

# Adicionar ExamId a questões já processadas
python main.py --update-existing

# Processar múltiplos arquivos
for arquivo in *.txt; do
    python main.py "$arquivo" -o "questoes_$(basename "$arquivo" .txt)"
done

# Analisar tags de clusters
python analisar_tags_clusters.py


1
Enunciado da primeira questão...
(A) Primeira alternativa
(B) Segunda alternativa  
(C) Terceira alternativa
(D) Quarta alternativa

2
Enunciado da segunda questão...
(A) Primeira alternativa
(B) Segunda alternativa
(C) Terceira alternativa
(D) Quarta alternativa

1
Enunciado da primeira questão...
(A) Primeira alternativa
(B) Segunda alternativa  
(C) Terceira alternativa
(D) Quarta alternativa

2
Enunciado da segunda questão...
(A) Primeira alternativa
(B) Segunda alternativa
(C) Terceira alternativa
(D) Quarta alternativa