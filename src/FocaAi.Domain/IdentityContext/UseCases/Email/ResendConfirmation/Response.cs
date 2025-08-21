namespace FocaAi.Domain.IdentityContext.UseCases.Email.ResendConfirmation;

public class Response : SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}