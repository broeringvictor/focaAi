// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\AdminUnlock\Request.cs
using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Account.AdminUnlock;

public readonly record struct Request(string UserName) : IRequest<Response>;

