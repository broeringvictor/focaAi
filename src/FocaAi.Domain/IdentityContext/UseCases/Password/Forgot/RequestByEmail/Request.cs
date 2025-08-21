using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.RequestByEmail;

public record Request(ForgotPasswordRequestDto Data) : IRequest<Response>;
