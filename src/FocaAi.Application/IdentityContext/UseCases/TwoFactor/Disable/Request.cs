using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.Disable;

public record Request(string UserName) : IRequest<Response>;