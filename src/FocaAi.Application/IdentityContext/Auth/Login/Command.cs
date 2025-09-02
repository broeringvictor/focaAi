using MediatR;

namespace FocaAi.Application.IdentityContext.Auth.Login;

public record Command(LoginDto Data) : IRequest<Response>;