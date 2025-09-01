namespace FocaAi.Application.StudyContext.FlashCard.IA.GenerateEmbeddings;

public class Response : SharedContext.Responses.Response
{
    protected Response()
    {
    }

    public Response(string message, int statusCode)
    {
        Message = message;
        StatusCode = statusCode;
    }


}