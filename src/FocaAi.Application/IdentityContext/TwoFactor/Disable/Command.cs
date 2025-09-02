using MediatR;

namespace FocaAi.Application.IdentityContext.TwoFactor.Disable;

public record Command(string UserName) : IRequest<Response>;