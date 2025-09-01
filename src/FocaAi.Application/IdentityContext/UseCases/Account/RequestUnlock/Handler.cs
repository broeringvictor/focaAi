// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\RequestUnlock\Handler.cs

using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.Account.RequestUnlock.Contracts;
using FocaAi.Application.Shared.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Account.RequestUnlock;

public class Handler(IRepository repository, IEmailService emailService) : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Invalid user account.", 400);

        var user = await repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Invalid user account.", 400);

        var token = await repository.GenerateUnlockTokenAsync(user);
        await emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.UnlocKAccountRequested, token));

        return new Response($"An unlock email request has been sent to user - {request.UserName}.", 200);
    }
}