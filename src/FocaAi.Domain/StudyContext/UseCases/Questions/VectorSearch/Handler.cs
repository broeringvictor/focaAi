using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        // 1. Validações básicas
        if (dto.TopK <= 0)
            return new Response("TopK deve ser maior que zero", 400);
        if (dto.QuestionId is null && string.IsNullOrWhiteSpace(dto.Query))
            return new Response("Informe QuestionId ou Query", 400);

        // 2. Recupera questão base se fornecida
        Question? baseQuestion = null;
        if (dto.QuestionId is not null)
            try
            {
                baseQuestion = await repository.GetQuestionByIdAsync(dto.QuestionId.Value, cancellationToken);
                if (baseQuestion is null || baseQuestion.VectorEmbedding == null)
                    return new Response("Questão base não encontrada ou sem embedding", 404);
            }
            catch
            {
                return new Response("Erro ao recuperar questão base", 500);
            }

        // 3. Recupera demais questões com embeddings
        List<Question> allWithEmbeddings;
        string[]? filterTerms = null;
        if (!string.IsNullOrWhiteSpace(dto.Query))
            filterTerms = dto.Query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => t.ToLowerInvariant()).Distinct().ToArray();
        try
        {
            allWithEmbeddings = await repository.GetQuestionsWithEmbeddingsAsync(
                dto.SubjectsId,
                filterTerms,
                dto.MatchAllTerms,
                cancellationToken);
            if (allWithEmbeddings.Count == 0)
                return new Response("Nenhuma questão com embedding disponível", 404);
        }
        catch
        {
            return new Response("Erro ao recuperar questões", 500);
        }

        // 3.a Aplica filtro de área se SubjectsId informado
        IEnumerable<Question> filtered = allWithEmbeddings;
        if (dto.SubjectsId is not null)
            filtered = filtered.Where(q => q.SubjectsId == dto.SubjectsId);

        // 3.b Remove base se houver
        if (dto.QuestionId is not null)
            filtered = filtered.Where(q => q.Id != dto.QuestionId);

        // 3.c Filtro lexical opcional baseado em Query (pré-vetorial) para reduzir candidato
        var query = dto.Query?.Trim();
        var terms = Array.Empty<string>();
        if (!string.IsNullOrWhiteSpace(query))
        {
            terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => t.ToLowerInvariant())
                .Distinct()
                .ToArray();
            if (terms.Length > 0) filtered = filtered.Where(q => TextMatches(q.Statement, terms, dto.MatchAllTerms));
        }

        var candidates = filtered.Where(q => q.VectorEmbedding != null).ToList();
        if (candidates.Count == 0)
            return new Response("Sem candidatos para comparação", 200);

        float[]? baseNormVector = null; // vetor normalizado
        int dimension;
        if (baseQuestion is not null)
        {
            float[] baseVector;
            try
            {
                baseVector = BytesToFloatArray(baseQuestion.VectorEmbedding!);
            }
            catch
            {
                return new Response("Falha ao decodificar embedding da questão base", 500);
            }

            dimension = baseVector.Length;
            if (dimension == 0) return new Response("Embedding da questão base vazio", 500);
            var baseNorm = L2(baseVector);
            if (baseNorm == 0) return new Response("Vetor de consulta inválido (norma zero)", 400);
            baseNormVector = new float[dimension];
            for (var i = 0; i < dimension; i++)
                baseNormVector[i] = (float)(baseVector[i] / baseNorm);
        }
        else
        {
            // Query textual sem QuestionId: heurística para gerar pseudo-vetor
            // Estratégia simples: média dos embeddings dos primeiros N candidatos lexicais (limit 20)
            var seedEmbeddings = candidates.Take(20).Select(q => BytesToFloatArray(q.VectorEmbedding!)).ToList();
            if (seedEmbeddings.Count == 0) return new Response("Não há embeddings para compor vetor da query", 404);
            dimension = seedEmbeddings[0].Length;
            if (seedEmbeddings.Any(v => v.Length != dimension))
                return new Response("Dimensões inconsistentes de embeddings", 500);
            var accum = new double[dimension];
            foreach (var v in seedEmbeddings)
                for (var i = 0; i < dimension; i++)
                    accum[i] += v[i];
            baseNormVector = new float[dimension];
            for (var i = 0; i < dimension; i++) baseNormVector[i] = (float)(accum[i] / seedEmbeddings.Count);
            // Normaliza
            var norm = L2(baseNormVector);
            if (norm == 0) return new Response("Pseudo-vetor degenerado", 500);
            for (var i = 0; i < dimension; i++) baseNormVector[i] = (float)(baseNormVector[i] / norm);
        }

        var k = dto.TopK;
        if (k > candidates.Count) k = candidates.Count; // limita

        // Estrutura TopK (min-heap) manual para evitar ordenar toda a lista
        var heapScores = new List<(float Score, int Index)>(k + 1);

        // Buffer pool opcional para normalização de cada vetor
        for (var idx = 0; idx < candidates.Count; idx++)
        {
            var q = candidates[idx];
            float[] vec;
            try
            {
                vec = BytesToFloatArray(q.VectorEmbedding!);
            }
            catch
            {
                continue;
            }

            if (vec.Length != dimension)
                return new Response("Dimensões inconsistentes de embeddings", 500);

            var norm = L2(vec);
            if (norm == 0) continue; // ignora vetores degenerados

            // Dot com vetor base normalizado (normaliza componente a componente no ato para evitar alocação extra)
            var dot = 0d;
            for (var c = 0; c < dimension; c++)
                dot += vec[c] / norm * baseNormVector![c];

            var score = (float)dot; // já é cos se ambos normalizados
            if (float.IsNaN(score) || float.IsInfinity(score)) score = 0f;
            if (score > 1f) score = 1f;
            else if (score < -1f) score = -1f;

            // Inserção no min-heap TopK
            if (heapScores.Count < k)
            {
                heapScores.Add((score, idx));
                HeapifyUp(heapScores, heapScores.Count - 1);
            }
            else if (k > 0 && score > heapScores[0].Score)
            {
                heapScores[0] = (score, idx);
                HeapifyDown(heapScores, 0);
            }
        }

        if (heapScores.Count == 0)
            return new Response("Nenhuma questão similar encontrada", 200);

        // Extrai e ordena decrescente
        var ordered = heapScores.OrderByDescending(h => h.Score)
            .Select(h => new QuestionResult(candidates[h.Index].Id, candidates[h.Index].Statement, h.Score))
            .ToList();

        if (ordered.All(r => Math.Abs(r.Score) < 1e-6))
            return new Response(ordered,
                "Todos os scores são 0. Verifique se os embeddings não estão vazios, iguais ou muito ortogonais.");

        return new Response(ordered);
    }

    private static float[] BytesToFloatArray(byte[] bytes)
    {
        // Idealmente: armazenar sempre em float32 (4 bytes). Mantida heurística para compatibilidade.
        if (bytes.Length % 4 == 0)
        {
            var count = bytes.Length / 4;
            var floats = new float[count];
            for (var i = 0; i < count; i++)
                floats[i] = BitConverter.ToSingle(bytes, i * 4);
            return floats;
        }

        if (bytes.Length % 16 == 0) return DecodeDecimalLikeVector(bytes);
        throw new ArgumentException("Tamanho inválido do array de bytes para conversão em vetor", nameof(bytes));
    }

    private static float[] DecodeDecimalLikeVector(byte[] bytes)
    {
        var count = bytes.Length / 16;
        var arr = new float[count];
        for (var i = 0; i < count; i++)
        {
            var o = i * 16;
            arr[i] = DecodeOne(bytes, o);
        }

        return arr;
    }

    private static float DecodeOne(byte[] b, int o)
    {
        // Mantida heurística original (simplificada) – recomendável migrar para armazenamento puro em float32.
        var candidates = new List<float>(6);

        static float Build(int lo, int mid, int hi, int flags)
        {
            var neg = (flags & unchecked((int)0x80000000)) != 0;
            var scale = (byte)((flags >> 16) & 0x7F);
            try
            {
                return (float)new decimal(lo, mid, hi, neg, scale);
            }
            catch
            {
                return 0f;
            }
        }

        var a = BitConverter.ToInt32(b, o);
        var c = BitConverter.ToInt32(b, o + 4);
        var d = BitConverter.ToInt32(b, o + 8);
        var f = BitConverter.ToInt32(b, o + 12);
        candidates.Add(Build(a, c, d, f));
        candidates.Add(Build(a, d, c, f));
        candidates.Add(Build(c, a, d, f));
        candidates.Add(Build(d, c, a, f));
        candidates.Add(Build(c, d, a, f));
        candidates.Add(Build(d, a, c, f));
        var best = 0f;
        var bestScore = double.MaxValue;
        foreach (var v in candidates)
        {
            var abs = Math.Abs(v);
            double score = abs;
            if (abs <= 20f) score -= 1000;
            if (score < bestScore && !float.IsNaN(v) && !float.IsInfinity(v))
            {
                bestScore = score;
                best = v;
            }
        }

        if (float.IsNaN(best) || float.IsInfinity(best) || Math.Abs(best) > 1000f) return 0f;
        return best;
    }

    private static double L2(float[] v)
    {
        var sum = 0d;
        for (var i = 0; i < v.Length; i++)
        {
            double x = v[i];
            sum += x * x;
        }

        return Math.Sqrt(sum);
    }

    private static bool TextMatches(string statement, string[] terms, bool matchAll)
    {
        if (terms.Length == 0) return true;
        if (string.IsNullOrWhiteSpace(statement)) return false;
        var text = statement.ToLowerInvariant();
        if (matchAll)
            return terms.All(t => text.Contains(t));
        return terms.Any(t => text.Contains(t));
    }

    #region Min-Heap helpers

    private static void HeapifyUp(List<(float Score, int Index)> heap, int i)
    {
        while (i > 0)
        {
            var parent = (i - 1) / 2;
            if (heap[parent].Score <= heap[i].Score) break; // min-heap
            (heap[parent], heap[i]) = (heap[i], heap[parent]);
            i = parent;
        }
    }

    private static void HeapifyDown(List<(float Score, int Index)> heap, int i)
    {
        var n = heap.Count;
        while (true)
        {
            var l = 2 * i + 1;
            var r = l + 1;
            var smallest = i;
            if (l < n && heap[l].Score < heap[smallest].Score) smallest = l;
            if (r < n && heap[r].Score < heap[smallest].Score) smallest = r;
            if (smallest == i) break;
            (heap[i], heap[smallest]) = (heap[smallest], heap[i]);
            i = smallest;
        }
    }

    #endregion
}