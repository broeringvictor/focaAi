namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.VectorSearch;

/// <summary>
///     Resposta da busca vetorial de questões relacionadas a um FlashCard.
/// </summary>
public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    public Response(List<QuestionResult> items, string? message = null)
    {
        StatusCode = 200;
        Items = items;
        Message = message ?? string.Empty;
    }

    public List<QuestionResult> Items { get; set; } = new();
}