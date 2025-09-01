using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Auth.Login;

public record Request(LoginDto Data) : IRequest<Response>;