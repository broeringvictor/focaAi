using MediatR;

namespace FocaAi.Application.IdentityContext.Password.Forgot.VerifyByEmail;

public record Command(ForgotPasswordVerifyDto Data) : IRequest<Response>;