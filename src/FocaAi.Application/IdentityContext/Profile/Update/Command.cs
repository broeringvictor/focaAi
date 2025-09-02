using MediatR;

namespace FocaAi.Application.IdentityContext.Profile.Update;

public readonly record struct Command(string UserName, UpdateDto Data) : IRequest<Response>;