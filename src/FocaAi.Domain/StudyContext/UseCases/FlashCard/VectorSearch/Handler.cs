using FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch.Contracts;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        // 1. Validar DTO
        if (dto.FlashCardId is null)
            return new Response("O Id do FlashCard é obrigatório.", 400);

        // 2. Obter o FlashCard base e seu vetor
        var baseFlashCard = await repository.GetFlashCardWithEmbeddingAsync(dto.FlashCardId.Value, cancellationToken);
        if (baseFlashCard is null)
            return new Response("FlashCard não encontrado ou não possui um vetor de embedding.", 404);

        float[] baseVector;
        try
        {
            baseVector = BytesToFloatArray(baseFlashCard.VectorEmbedding!);
        }
        catch
        {
            return new Response("Falha ao decodificar o embedding do FlashCard base.", 500);
        }

        // 3. Normalizar o vetor do FlashCard
        var dimension = baseVector.Length;
        var baseNorm = L2(baseVector);
        if (baseNorm == 0)
            return new Response("Vetor do FlashCard é inválido (norma zero).", 400);

        var baseNormVector = new float[dimension];
        for (var i = 0; i < dimension; i++)
            baseNormVector[i] = (float)(baseVector[i] / baseNorm);

        // 4. Obter todas as questões que possuem embeddings
        var candidateQuestions = await repository.GetQuestionsWithEmbeddingsAsync(cancellationToken);
        if (candidateQuestions.Count == 0)
            return new Response("Nenhuma questão com embedding disponível para comparação.", 404);

        var k = Math.Min(dto.TopK, candidateQuestions.Count);
        var heapScores = new List<(float Score, int Index)>(k + 1);

        // 5. Calcular similaridade e encontrar o Top K usando min-heap
        for (var idx = 0; idx < candidateQuestions.Count; idx++)
        {
            var question = candidateQuestions[idx];
            float[] questionVec;
            try
            {
                questionVec = BytesToFloatArray(question.VectorEmbedding!);
            }
            catch { continue; } // Pula questões com embedding malformado

            if (questionVec.Length != dimension) continue; // Pula dimensões inconsistentes

            var questionNorm = L2(questionVec);
            if (questionNorm == 0) continue; // Pula vetores degenerados

            var dotProduct = 0d;
            for (var i = 0; i < dimension; i++)
                dotProduct += (questionVec[i] / questionNorm) * baseNormVector[i];

            var score = (float)dotProduct;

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
            return new Response("Nenhuma questão similar encontrada.", 200);

        // 6. Formatar o resultado
        var orderedResults = heapScores.OrderByDescending(h => h.Score)
            .Select(h => new QuestionResult(
                candidateQuestions[h.Index].Id,
                candidateQuestions[h.Index].Statement,
                h.Score))
            .ToList();

        return new Response(orderedResults);
    }

    #region Helper Methods (Reused)
    
    private static float[] BytesToFloatArray(byte[] bytes)
    {
        if (bytes.Length % 4 != 0)
            throw new ArgumentException("Tamanho do array de bytes inválido para conversão.", nameof(bytes));
        
        var floatCount = bytes.Length / 4;
        var floatArray = new float[floatCount];
        Buffer.BlockCopy(bytes, 0, floatArray, 0, bytes.Length);
        return floatArray;
    }
    
    private static double L2(IReadOnlyList<float> v)
    {
        var sum = 0d;
        foreach (var t in v)
            sum += (double)t * t;
        return Math.Sqrt(sum);
    }

    private static void HeapifyUp(List<(float Score, int Index)> heap, int i)
    {
        while (i > 0)
        {
            var parent = (i - 1) / 2;
            if (heap[parent].Score <= heap[i].Score) break;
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