namespace FocaAi.Application.StudyContext.Deck.StudyFlashcard;

/// <summary>
/// Response padrão contendo status, mensagem e (quando aplicável) dados para estudo de flashcard.
/// </summary>
public sealed class Response : SharedContext.Responses.Response
{
    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message)
    {
        Message = message;
        StatusCode = 204;
    }

    public ResponseData? Data { get; private set; }
}
