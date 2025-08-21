namespace FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;

public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}