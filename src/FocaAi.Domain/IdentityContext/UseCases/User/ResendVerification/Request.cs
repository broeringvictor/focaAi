using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification;


public record Request(ResendVerificationDto Data) : IRequest<Response>;