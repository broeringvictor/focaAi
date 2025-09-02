// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\Lock\Command.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.Account.Lock;

public readonly record struct Command(string UserName) : IRequest<Response>;