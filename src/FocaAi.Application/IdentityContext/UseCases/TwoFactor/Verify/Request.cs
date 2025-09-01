using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.Verify;

public record Request(string UserName, string VerificationCode) : IRequest<Response>;