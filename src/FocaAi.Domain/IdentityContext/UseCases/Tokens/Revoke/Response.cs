namespace FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke;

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