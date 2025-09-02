// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\RequestUnlock\Command.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.Account.RequestUnlock;

public readonly record struct Command(string UserName) : IRequest<Response>;