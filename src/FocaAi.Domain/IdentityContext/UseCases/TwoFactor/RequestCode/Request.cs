using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.TwoFactor.RequestCode;

public record Request(string UserName) : IRequest<Response>;
