using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Register;

public record Request(CreateUserDto Data) : IRequest<Response>;
