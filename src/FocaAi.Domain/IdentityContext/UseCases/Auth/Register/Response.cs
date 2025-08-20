using FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;
using ResponseData = FocaAi.Domain.IdentityContext.UseCases.Auth.Login.ResponseData;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Register;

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