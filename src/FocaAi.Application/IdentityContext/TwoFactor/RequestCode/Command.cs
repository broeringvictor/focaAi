using MediatR;

namespace FocaAi.Application.IdentityContext.TwoFactor.RequestCode;

public record Command(string UserName) : IRequest<Response>;