// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\RequestUnlock\Request.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Account.RequestUnlock;

public readonly record struct Request(string UserName) : IRequest<Response>;