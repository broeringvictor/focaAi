using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Tokens.Refresh;

public record Request(string JwtToken, string RefreshToken) : IRequest<Response>;
