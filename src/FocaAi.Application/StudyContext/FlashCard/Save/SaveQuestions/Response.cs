namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions;

public class Response : SharedContext.Responses.Response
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