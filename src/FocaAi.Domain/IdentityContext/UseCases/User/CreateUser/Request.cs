using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser;

public record Request(
    string Email,
    string Password
    
) : IRequest<Response>;