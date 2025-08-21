namespace FocaAi.Domain.IdentityContext.UseCases.Email.ConfirmEmail;

public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}