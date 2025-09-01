// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\Lock\Request.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Account.Lock;

public readonly record struct Request(string UserName) : IRequest<Response>;