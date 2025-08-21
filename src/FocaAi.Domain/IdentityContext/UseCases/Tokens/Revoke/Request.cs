using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke;

public record Request(string JwtToken) : IRequest<Response>;