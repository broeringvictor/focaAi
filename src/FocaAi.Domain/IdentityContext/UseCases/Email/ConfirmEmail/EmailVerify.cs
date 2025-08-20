// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Password\RequestReset\Request.cs

using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Email.ConfirmEmail;

public readonly record struct Request(string JwtToken, string Token, string NewPassword, string OldPassword) : IRequest<Response>;
