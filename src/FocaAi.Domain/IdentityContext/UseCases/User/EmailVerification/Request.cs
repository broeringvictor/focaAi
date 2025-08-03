using MediatR;

namespace FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification;


public record Request(EmailVerificationDto Data) : IRequest<Response>;