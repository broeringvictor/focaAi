namespace FocaAi.Domain.StudyContext.UseCases.Deck.GetNextQuestionBySubject;

public class Response : Domain.SharedContext.UseCases.Response
{
    protected Response() {}

    // Construtor para sucesso (200 OK)
    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }

    // Construtor para casos onde não há o que estudar (204 No Content)
    public Response(string message)
    {
        Message = message;
        StatusCode = 204; // No Content é um bom status para este caso
    }
    
    // Construtor para erros
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public ResponseData? Data { get; private set; }
}