using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Auth.Register;

public record Request(CreateUserDto Data) : IRequest<Response>;