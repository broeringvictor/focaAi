namespace FocaAi.Application.IdentityContext.UseCases.Email.RequestConfirmation;

public class Response : Domain.SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}