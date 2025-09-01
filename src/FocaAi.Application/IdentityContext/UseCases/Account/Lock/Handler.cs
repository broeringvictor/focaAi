// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\Lock\Handler.cs

using FocaAi.Application.IdentityContext.Enums;
using FocaAi.Application.IdentityContext.UseCases.Account.Lock.Contracts;
using FocaAi.Application.Shared.Contracts;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace FocaAi.Application.IdentityContext.UseCases.Account.Lock;

public class Handler(IRepository repository, IEmailService emailService, IConfiguration configuration)
    : IRequestHandler<Request, Response>
{
    public async Task<Response> Handle(Request request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return new Response("Invalid credentials supplied.", 400);

        var user = await repository.FindByNameAsync(request.UserName);
        if (user is null)
            return new Response("Invalid credentials supplied.", 400);

        var confVal = configuration.GetSection("SystemDefaults:AdminLocksAccountLifeSpan").Value;
        var adminLockoutDuration = int.TryParse(confVal, out var parsed) ? parsed : 7;
        var lockoutEnd = DateTimeOffset.UtcNow.AddDays(adminLockoutDuration);
        var result = await repository.LockUntilAsync(user, lockoutEnd);
        if (!result.Succeeded)
        {
            var errorMessage = string.Join("\n", result.Errors.Select(e => e.Description));
            return new Response(errorMessage, 400);
        }

        await emailService.SendTransactionalEmailAsync(new EmailRequest(user, EmailType.AccountLocked));
        return new Response($"User {request.UserName}'s account has been locked.", 200);
    }
}