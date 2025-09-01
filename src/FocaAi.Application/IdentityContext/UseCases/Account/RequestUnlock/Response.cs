// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\RequestUnlock\Response.cs

namespace FocaAi.Application.IdentityContext.UseCases.Account.RequestUnlock;

public class Response : Domain.SharedContext.UseCases.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}