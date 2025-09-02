using MediatR;

namespace FocaAi.Application.IdentityContext.Tokens.Refresh;

public record Command(string JwtToken, string RefreshToken) : IRequest<Response>;