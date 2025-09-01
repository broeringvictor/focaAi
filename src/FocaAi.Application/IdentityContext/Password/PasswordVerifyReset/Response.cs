namespace FocaAi.Application.IdentityContext.Password.PasswordVerifyReset;

public class Response : SharedContext.Responses.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}