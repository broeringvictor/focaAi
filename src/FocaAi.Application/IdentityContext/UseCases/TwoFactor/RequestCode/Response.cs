namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.RequestCode;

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
}