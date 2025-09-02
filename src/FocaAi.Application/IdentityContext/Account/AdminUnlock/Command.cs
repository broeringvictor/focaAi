// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\AdminUnlock\Command.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.Account.AdminUnlock;

public readonly record struct Command(string UserName) : IRequest<Response>;