using MediatR;

namespace FocaAi.Application.IdentityContext.TwoFactor.Verify;

public record Request(string UserName, string VerificationCode) : IRequest<Response>;