using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Profile.Update;

public readonly record struct Request(string UserName, UpdateDto Data) : IRequest<Response>;

