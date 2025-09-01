using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.RequestCode;

public record Request(string UserName) : IRequest<Response>;