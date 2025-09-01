// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\AdminUnlock\Response.cs

namespace FocaAi.Application.IdentityContext.Account.AdminUnlock;

public class Response : SharedContext.Responses.Response
{
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    protected Response()
    {
    }
}