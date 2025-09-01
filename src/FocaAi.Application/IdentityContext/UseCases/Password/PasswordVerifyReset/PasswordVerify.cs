// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Password\RequestReset\Request.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Password.PasswordVerifyReset;

public readonly record struct Request(string JwtToken, string Token, string NewPassword, string OldPassword)
    : IRequest<Response>;