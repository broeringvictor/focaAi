using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Profile.Get;

public readonly record struct Request(string UserName) : IRequest<Response>;