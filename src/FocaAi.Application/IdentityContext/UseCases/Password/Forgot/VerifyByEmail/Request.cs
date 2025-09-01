using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;

public record Request(ForgotPasswordVerifyDto Data) : IRequest<Response>;