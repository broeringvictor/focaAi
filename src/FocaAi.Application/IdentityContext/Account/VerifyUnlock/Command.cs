// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\VerifyUnlock\Command.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.Account.VerifyUnlock;

public readonly record struct Command(string UserName, string Token) : IRequest<Response>;