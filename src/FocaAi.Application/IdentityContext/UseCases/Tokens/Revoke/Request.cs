using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Tokens.Revoke;

public record Request(string JwtToken) : IRequest<Response>;