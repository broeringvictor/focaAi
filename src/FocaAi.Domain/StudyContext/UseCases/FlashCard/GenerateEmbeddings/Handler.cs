using System.Text;
using System.Text.Json;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Contracts;
using MediatR;
// Note: This using for FlashCard entity might need to be adjusted based on your project structure.
// using FocaAi.Domain.StudyContext.Entities; 

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings;

/// <summary>
///     Handler para gerar e persistir o embedding vetorial de um FlashCard.
/// </summary>
public sealed class Handler(
    IRepository repository,
    IService service
) : IRequestHandler<Request, Response>
{
    // Mova para configuração para poder usar text-embedding-3-large (3072)
    private const int ExpectedEmbeddingDimension = 1536; // Matching the model in Service.cs

    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        // 1. Buscar o FlashCard específico pelo ID.
        var flashCard = await repository.GetByIdAsync(request.FlashcardId, request.UserId, cancellationToken);
        if (flashCard is null)
            return new Response("FlashCard não encontrado.", 404);
            
        // 2. Limpar o JSON e extrair o texto puro do Statement.
        var plainText = ExtractTextFromJson(flashCard.Statement);
        if (string.IsNullOrWhiteSpace(plainText))
            return new Response("O conteúdo do FlashCard está vazio ou inválido para gerar embedding.", 400);

        // 3. Gerar o embedding a partir do texto limpo.

        var embeddingsList = await service.CreateEmbeddingsBatchAsync([plainText], cancellationToken);

        // --- FIX: Safely extract the single embedding from the list ---
        var embedding = embeddingsList?.FirstOrDefault();

        // 4. Validar, normalizar e atribuir o embedding.
        // --- FIX: Check the .Length of the float[], not the list ---
        if (embedding is not { Length: ExpectedEmbeddingDimension })
            return new Response("Falha ao gerar o embedding com a dimensão esperada.", 500);

        // --- FIX: Pass the single float[] to the helper methods ---
        NormalizeEmbedding(embedding);
        var embeddingBytes = ConvertEmbeddingToBytes(embedding);
        
        flashCard.SetEmbedding(embeddingBytes); 

        // 5. Persistir a alteração no banco de dados.
        await repository.SaveChangesAsync(cancellationToken);

        // --- FIX: Use the correct constructor for a successful response ---
        var updatedItem = new Item(flashCard.Id, true);
        return new Response(1, 1, [updatedItem], "Embedding gerado e salvo com sucesso.");
    }

    // ... (O resto da classe 'ExtractTextFromJson', 'ParseJsonNode', etc. permanece o mesmo)
    
    /// <summary>
    ///     Navega na estrutura JSON do editor de texto e extrai o conteúdo textual puro.
    /// </summary>
    private static string ExtractTextFromJson(string? jsonContent)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
            return string.Empty;

        var sb = new StringBuilder();
        try
        {
            using var jsonDoc = JsonDocument.Parse(jsonContent);
            var root = jsonDoc.RootElement;
            ParseJsonNode(root, sb);
        }
        catch (JsonException)
        {
            return jsonContent;
        }

        return sb.ToString();
    }

    /// <summary>
    ///     Método recursivo que navega pelos nós "content" do JSON para extrair texto.
    /// </summary>
    private static void ParseJsonNode(JsonElement node, StringBuilder sb)
    {
        if (node.TryGetProperty("text", out var textElement))
        {
            sb.Append(textElement.GetString()).Append(' ');
        }

        if (node.TryGetProperty("content", out var contentElement) && contentElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var childNode in contentElement.EnumerateArray())
            {
                ParseJsonNode(childNode, sb);
            }
        }
    }
    
    private static void NormalizeEmbedding(float[] embedding)
    {
        // Using double for precision during calculation
        var norm = Math.Sqrt(embedding.Sum(v => (double)v * v));
        if (norm > 1e-5) // Avoid division by zero
        {
            for (var i = 0; i < embedding.Length; i++)
            {
                embedding[i] = (float)(embedding[i] / norm);
            }
        }
    }

    private static byte[] ConvertEmbeddingToBytes(float[] embedding)
    {
        var bytes = new byte[embedding.Length * sizeof(float)];
        Buffer.BlockCopy(embedding, 0, bytes, 0, bytes.Length);
        return bytes;
    }
}