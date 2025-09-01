// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Password\RequestReset\Request.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Email.ResendConfirmation;

public readonly record struct Request(string UserName) : IRequest<Response>;