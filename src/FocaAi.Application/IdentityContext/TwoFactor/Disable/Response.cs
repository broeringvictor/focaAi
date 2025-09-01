namespace FocaAi.Application.IdentityContext.TwoFactor.Disable;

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