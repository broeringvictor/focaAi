// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\VerifyUnlock\Request.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Account.VerifyUnlock;

public readonly record struct Request(string UserName, string Token) : IRequest<Response>;