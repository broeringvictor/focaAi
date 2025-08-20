using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Disable;

public record Request(string UserName) : IRequest<FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Disable.Response>;
