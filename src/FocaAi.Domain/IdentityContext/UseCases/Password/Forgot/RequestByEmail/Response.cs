namespace FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.RequestByEmail;

public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}