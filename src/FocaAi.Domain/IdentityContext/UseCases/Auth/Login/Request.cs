using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Login;


public record Request(LoginDto Data) : IRequest<Response>;