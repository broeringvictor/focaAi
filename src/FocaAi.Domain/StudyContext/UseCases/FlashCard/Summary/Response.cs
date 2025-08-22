namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;

public sealed class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message, List<ResponseItem> data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }

    public List<ResponseItem>? Data { get; set; }
}
