using MediatR;

namespace FocaAi.Application.IdentityContext.UseCases.Password.Forgot.RequestByEmail;

public record Request(ForgotPasswordRequestDto Data) : IRequest<Response>;