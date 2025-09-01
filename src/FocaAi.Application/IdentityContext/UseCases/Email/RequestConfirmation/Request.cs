using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Email.RequestConfirmation;

public readonly record struct Request(string UserName) : IRequest<Response>;