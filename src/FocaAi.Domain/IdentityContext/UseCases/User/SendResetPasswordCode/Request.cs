using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode;


public record Request(SendResetPasswordCodeDto Data) : IRequest<Response>;