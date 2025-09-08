using FocaAi.Application.StudyContext.Questions.VectorSearch.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using MediatR;

namespace FocaAi.Application.StudyContext.Questions.VectorSearch;

/// <summary>
/// Handles a semantic / lexical hybrid vector similarity search for questions.
/// Performs:
/// 1) Input validation
/// 2) Optional base question retrieval
/// 3) Candidate filtering (subjects, lexical terms)
/// 4) Pseudo-vector building when only text query is provided
/// 5) Cosine similarity (via normalized dot product)
/// 6) Efficient Top-K using a min-heap to avoid full sort
/// </summary>
/// <param name="repository">Question repository with embedding access.</param>
/// <remarks>
/// Designed to be allocation-conscious:
/// - Avoids sorting the full candidate list (uses min-heap)
/// - Normalizes on the fly
/// - Allows fallback pseudo-vector when only textual query exists
/// </remarks>
public class Handler(IRepository repository) : IRequestHandler<Command, Response>
{
    /// <summary>
    /// Executes the vector (cosine) similarity workflow returning the TopK most similar questions.
    /// </summary>
    /// <param name="command">Incoming command containing query parameters.</param>
    /// <param name="cancellationToken">Token for cooperative cancellation.</param>
    /// <returns>Response containing ordered similar questions or informative message.</returns>
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        var dto = command.Dto;
        // 1. Basic validations
        if (dto.TopK <= 0)
            return new Response("TopK deve ser maior que zero", 400);
        if (dto.QuestionId is null && string.IsNullOrWhiteSpace(dto.Query))
            return new Response("Informe QuestionId ou Query", 400);

        // 2. Base question retrieval (if QuestionId provided) + embedding integrity check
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

        // 3. Candidate retrieval + optional lexical pre-filter to shrink search space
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

        // 3.a 3.b 3.c: layered filtering (subject -> exclude base -> lexical terms)
        IEnumerable<Question> filtered = allWithEmbeddings;
        if (dto.SubjectsId is not null)
            filtered = filtered.Where(q => q.SubjectsId == dto.SubjectsId);
        if (dto.QuestionId is not null)
            filtered = filtered.Where(q => q.Id != dto.QuestionId);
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

    /// <summary>
    /// Converts a raw byte array into a float vector.
    /// Prefers 4-byte aligned float32; if not, falls back to a 16-byte block heuristic decoding.
    /// </summary>
    /// <param name="bytes">Raw bytes representing an embedding.</param>
    /// <returns>Float vector.</returns>
    /// <exception cref="ArgumentException">Thrown if format is not recognized.</exception>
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

    /// <summary>
    /// Decodes a float vector from a buffer whose length is a multiple of 16 bytes.
    /// Each 16-byte segment is heuristically interpreted as a rearranged decimal internal layout,
    /// selecting the "most reasonable" candidate (near zero, non-NaN, bounded).
    /// </summary>
    /// <param name="bytes">Buffer with 16-byte blocks.</param>
    /// <returns>Decoded float array.</returns>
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

    /// <summary>
    /// Attempts multiple permutations of 4 Int32 parts to reconstruct a plausible decimal,
    /// converts to float, and selects the best candidate based on simple scoring heuristics.
    /// </summary>
    /// <param name="b">Source byte array.</param>
    /// <param name="o">Offset of the 16-byte block.</param>
    /// <returns>Recovered float or 0f if invalid.</returns>
    private static float DecodeOne(byte[] b, int o)
    {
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

    /// <summary>
    /// Computes L2 (Euclidean) norm of a float vector.
    /// </summary>
    /// <param name="v">Vector.</param>
    /// <returns>Norm (non-negative).</returns>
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

    /// <summary>
    /// Performs simple lexical filtering: AND or OR matching of lower-cased terms.
    /// Used as a pre-vector sieve to reduce candidates early.
    /// </summary>
    /// <param name="statement">Question statement text.</param>
    /// <param name="terms">Distinct normalized terms.</param>
    /// <param name="matchAll">If true requires all terms; otherwise any term.</param>
    /// <returns>True if passes lexical filter.</returns>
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
    /// <summary>
    /// Adjusts heap upwards (bubble-up) maintaining min-heap property by score.
    /// Used to keep current TopK smallest root (lowest score) for replacement.
    /// </summary>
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

    /// <summary>
    /// Adjusts heap downwards from root to restore min-heap invariant.
    /// </summary>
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