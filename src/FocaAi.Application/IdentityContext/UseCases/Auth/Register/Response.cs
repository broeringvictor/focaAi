using ResponseData = FocaAi.Application.IdentityContext.UseCases.Auth.Login.ResponseData;

namespace FocaAi.Application.IdentityContext.UseCases.Auth.Register;

public class Response : Domain.SharedContext.UseCases.Response
{
    protected Response()
    {
    }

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