using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;

public abstract record Request(CreateUserDto Data) : IRequest<Response>;