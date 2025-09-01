using MediatR;

namespace FocaAi.Application.IdentityContext.Tokens.Refresh;

public record Request(string JwtToken, string RefreshToken) : IRequest<Response>;