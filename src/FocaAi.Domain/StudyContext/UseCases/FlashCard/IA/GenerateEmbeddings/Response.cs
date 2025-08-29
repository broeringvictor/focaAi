using FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.GenerateEmbeddings;

public class Response : SharedContext.UseCases.Response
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