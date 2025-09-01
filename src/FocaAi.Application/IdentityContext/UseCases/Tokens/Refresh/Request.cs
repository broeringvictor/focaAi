using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Tokens.Refresh;

public record Request(string JwtToken, string RefreshToken) : IRequest<Response>;