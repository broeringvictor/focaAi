using MediatR;

namespace FocaAi.Application.IdentityContext.TwoFactor.Disable;

public record Request(string UserName) : IRequest<Response>;