using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Contracts;
using MediatR;
using System.Text; // Usado para construir o texto de forma eficiente

namespace FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;

/// <summary>
///     Handles the use case for generating and persisting vector embeddings for questions.
/// </summary>
public sealed class Handler(
    IRepository repository,
    IService service // O IService agora deve suportar processamento em lote
) : IRequestHandler<Request, Response>
{
    // O ideal é que isso venha de uma configuração para facilitar a troca de modelo (ex: small vs large)
    private const int ExpectedEmbeddingDimension = 1536;

    /// <summary>
    ///     Orchestrates the process of fetching questions, generating embeddings in batch, and saving them.
    /// </summary>
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        var questions = (await repository.GetQuestionsWithEmbeddingsAsync(request.Max, cancellationToken)).ToList();

        if (questions.Count == 0)
            return new Response("Nenhuma questão pendente de embedding.", 404); // Use 404 para "Não encontrado"

        
        // Criamos uma lista de textos de alta qualidade (Enunciado + Resposta Correta)
        var textsToEmbed = questions
            .Select(BuildFocusedEmbeddingInput) // Usa o método otimizado
            .ToList();


        // Seu IService e a implementação precisam ser adaptados para este método.
        var embeddings = await service.CreateEmbeddingsBatchAsync(textsToEmbed, cancellationToken);

        if (embeddings is null || embeddings.Count != questions.Count)
            return new Response("Falha ao gerar embeddings para o lote de questões.", 500); // Erro no serviço

        var items = new List<Item>();
        var updatedCount = 0;

        // --- OTIMIZAÇÃO 3: Processar os resultados em memória ---
        for (var i = 0; i < questions.Count; i++)
        {
            var question = questions[i];
            var embedding = embeddings[i];
            var wasSuccessful = false;

            // Validar, normalizar e atribuir o embedding gerado
            if (embedding is { Length: ExpectedEmbeddingDimension })
            {
                NormalizeEmbedding(embedding);
                var embeddingBytes = ConvertEmbeddingToBytes(embedding);
                question.SetEmbedding(embeddingBytes);
                
                wasSuccessful = true;
                updatedCount++;
            }
            
            items.Add(new Item(question.Id, wasSuccessful));
        }

        if (updatedCount > 0)
            await repository.SaveChangesAsync(cancellationToken);

        return new Response(questions.Count, updatedCount, items, "Operação concluída.");
    }

    /// <summary>
    ///     Combina o enunciado apenas com a alternativa correta para gerar um vetor de alta precisão.
    /// </summary>
    private static string BuildFocusedEmbeddingInput(Question question)
    {
        var correctAlternativeText = question.CorrectAnswer switch
        {
            CorrectAlternative.A => question.AlternativeA,
            CorrectAlternative.B => question.AlternativeB,
            CorrectAlternative.C => question.AlternativeC,
            CorrectAlternative.D => question.AlternativeD,
            // Adicione os casos E e F se existirem
            _ => string.Empty // Caso de segurança
        };

        var sb = new StringBuilder();
        sb.AppendLine($"Enunciado: {question.Statement}");
        sb.AppendLine($"Resposta Correta: {correctAlternativeText}");
        return sb.ToString();
    }

    /// <summary>
    ///     Normaliza o vetor para que ele tenha magnitude 1 (vetor unitário).
    ///     Isso é essencial para cálculos de similaridade de cosseno.
    /// </summary>
    private static void NormalizeEmbedding(float[] embedding)
    {
        var norm = Math.Sqrt(embedding.Sum(v => (double)v * v));
        if (norm > 1e-5) // Evita divisão por zero
        {
            for (var i = 0; i < embedding.Length; i++)
            {
                embedding[i] = (float)(embedding[i] / norm);
            }
        }
    }

    /// <summary>
    ///     Converte o array de floats do embedding para um array de bytes para armazenamento.
    /// </summary>
    private static byte[] ConvertEmbeddingToBytes(float[] embedding)
    {
        var bytes = new byte[embedding.Length * sizeof(float)];
        Buffer.BlockCopy(embedding, 0, bytes, 0, bytes.Length);
        return bytes;
    }
}