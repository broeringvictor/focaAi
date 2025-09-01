namespace FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail;

public class Response : SharedContext.Responses.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}