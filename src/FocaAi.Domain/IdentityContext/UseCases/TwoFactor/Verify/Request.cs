using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify;

public record Request(string UserName, string VerificationCode) : IRequest<Response>;

