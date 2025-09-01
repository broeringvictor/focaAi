// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\VerifyUnlock\Handler.cs

using FocaAi.Application.IdentityContext.UseCases.Account.VerifyUnlock.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Account.VerifyUnlock;

public class Handler(IRepository repository) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Username is missing", 400);
        if (string.IsNullOrWhiteSpace(request.Token))
            return new Response("Token is missing", 400);

        var user = await repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Invalid credentials supplied.", 400);

        var valid = await repository.VerifyUnlockTokenAsync(user, request.Token);
        if (!valid)
            return new Response("Invalid or expired token.", 400);

        var result = await repository.UnlockAsync(user);
        if (!result.Succeeded)
        {
            var errorMessage = string.Join("\n", result.Errors.Select(e => e.Description));
            return new Response(errorMessage, 400);
        }

        return new Response($"User {request.UserName}'s account has been unlocked.", 200);
    }
}