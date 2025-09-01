using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Email.ConfirmEmail;

public readonly record struct Request(string UserName, string Token) : IRequest<Response>;