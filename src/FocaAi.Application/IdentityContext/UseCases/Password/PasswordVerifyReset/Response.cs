namespace FocaAi.Application.IdentityContext.UseCases.Password.PasswordVerifyReset;

public class Response : Domain.SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}