using MediatR;

namespace FocaAi.Application.IdentityContext.Auth.Login;

public record Request(LoginDto Data) : IRequest<Response>;