// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\RequestUnlock\Handler.cs

using FocaAi.Application.IdentityContext.Account.RequestUnlock.Contracts;
using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.Shared.Contracts;
using MediatR;

namespace FocaAi.Application.IdentityContext.Account.RequestUnlock;

public class Handler(IRepository repository, IEmailService emailService) : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.UserName))
            return new Response("Invalid user account.", 400);

        var user = await repository.FindByNameAsync(command.UserName);
        if (user is null)
            return new Response("Invalid user account.", 400);

        var token = await repository.GenerateUnlockTokenAsync(user);
        await emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.UnlocKAccountRequested, token));

        return new Response($"An unlock email command has been sent to user - {command.UserName}.", 200);
    }
}