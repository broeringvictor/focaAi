using MediatR;

namespace FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail;

public record Request(ForgotPasswordRequestDto Data) : IRequest<Response>;