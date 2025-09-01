using MediatR;

namespace FocaAi.Application.IdentityContext.Email.RequestConfirmation;

public readonly record struct Request(string UserName) : IRequest<Response>;