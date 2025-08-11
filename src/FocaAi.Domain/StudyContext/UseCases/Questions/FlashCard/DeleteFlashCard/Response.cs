namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard;

public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }

    public Response(string message)
    {
        Message = message;
        StatusCode = 200;
    }
}
