using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate;

public record Request(
    string Email,
    string Password
) : IRequest<Response>;