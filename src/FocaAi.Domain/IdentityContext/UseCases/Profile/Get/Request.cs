using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Profile.Get;

public readonly record struct Request(string UserName) : IRequest<Response>;

