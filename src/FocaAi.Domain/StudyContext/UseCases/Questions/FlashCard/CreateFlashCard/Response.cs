namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard;

public class Response : SharedContext.UseCases.Response
{
    protected Response() { }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message, ResponseData data)
    {
        Message = message;
        StatusCode = 201;
        Data = data;
    }

    public ResponseData? Data { get; set; }
}

public record ResponseData(Guid Id, Guid UserId, string Statement, string? Title, Guid? SubjectsId);
