using MediatR;

namespace FocaAi.Application.IdentityContext.Email.RequestConfirmation;

public readonly record struct Command(string UserName) : IRequest<Response>;