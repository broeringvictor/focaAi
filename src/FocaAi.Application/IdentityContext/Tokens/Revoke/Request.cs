using MediatR;

namespace FocaAi.Application.IdentityContext.Tokens.Revoke;

public record Request(string JwtToken) : IRequest<Response>;