namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch;

/// <summary>
/// Resposta da busca vetorial de questões relacionadas a um FlashCard.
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

/// <summary>
/// Item de resultado contendo a questão e seu score de similaridade com o FlashCard.
/// </summary>
/// <param name="Id">Id da questão.</param>
/// <param name="Statement">Enunciado da questão.</param>
/// <param name="Score">Score de similaridade (cosseno).</param>
public record QuestionResult(Guid Id, string Statement, float Score);