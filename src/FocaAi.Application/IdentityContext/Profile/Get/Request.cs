using MediatR;

namespace FocaAi.Application.IdentityContext.Profile.Get;

public readonly record struct Request(string UserName) : IRequest<Response>;