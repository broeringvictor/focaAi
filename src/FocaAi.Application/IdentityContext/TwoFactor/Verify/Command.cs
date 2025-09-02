using MediatR;

namespace FocaAi.Application.IdentityContext.TwoFactor.Verify;

public record Command(string UserName, string VerificationCode) : IRequest<Response>;