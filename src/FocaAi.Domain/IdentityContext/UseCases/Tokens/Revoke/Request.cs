using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke;

public record Request(string JwtToken) : IRequest<FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke.Response>;
