using MediatR;

namespace FocaAi.Application.IdentityContext.Tokens.Revoke;

public record Command(string JwtToken) : IRequest<Response>;