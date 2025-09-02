// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Password\RequestReset\Command.cs

using MediatR;

namespace FocaAi.Application.IdentityContext.Password.RequestReset;

public readonly record struct Command(string JwtToken) : IRequest<Response>;