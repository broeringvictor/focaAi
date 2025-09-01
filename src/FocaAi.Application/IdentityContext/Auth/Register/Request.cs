using MediatR;

namespace FocaAi.Application.IdentityContext.Auth.Register;

public record Request(CreateUserDto Data) : IRequest<Response>;