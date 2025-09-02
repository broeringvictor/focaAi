using MediatR;

namespace FocaAi.Application.IdentityContext.Auth.Register;

public record Command(CreateUserDto Data) : IRequest<Response>;