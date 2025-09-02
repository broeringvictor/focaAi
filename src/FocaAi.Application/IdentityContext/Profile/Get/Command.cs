using MediatR;

namespace FocaAi.Application.IdentityContext.Profile.Get;

public readonly record struct Command(string UserName) : IRequest<Response>;