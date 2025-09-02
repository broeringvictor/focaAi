using MediatR;

namespace FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail;

public record Command(ForgotPasswordRequestDto Data) : IRequest<Response>;