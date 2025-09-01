namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard;

public sealed class Response : SharedContext.Responses.Response
{
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 200;
        Data = data;
    }

    public ResponseData? Data { get; set; }
}