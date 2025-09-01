using MediatR;

namespace FocaAi.Application.IdentityContext.Password.Forgot.VerifyByEmail;

public record Request(ForgotPasswordVerifyDto Data) : IRequest<Response>;