// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\VerifyUnlock\Response.cs

namespace FocaAi.Application.IdentityContext.UseCases.Account.VerifyUnlock;

public class Response : Domain.SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}