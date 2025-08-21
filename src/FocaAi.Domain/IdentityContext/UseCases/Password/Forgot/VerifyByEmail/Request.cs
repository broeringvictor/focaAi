using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;

public record Request(ForgotPasswordVerifyDto Data) : IRequest<Response>;
