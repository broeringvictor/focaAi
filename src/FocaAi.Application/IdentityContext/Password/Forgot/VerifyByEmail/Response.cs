namespace FocaAi.Application.IdentityContext.Password.Forgot.VerifyByEmail;

public class Response : SharedContext.Responses.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}