using MediatR;

namespace FocaAi.Application.IdentityContext.Profile.Update;

public readonly record struct Request(string UserName, UpdateDto Data) : IRequest<Response>;