using MediatR;

namespace FocaAi.Application.IdentityContext.TwoFactor.RequestCode;

public record Request(string UserName) : IRequest<Response>;