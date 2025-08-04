

namespace FocaAi.Domain.IdentityContext.UseCases.User.ResendVerification.Contracts;

public interface IService
{
    Task SendVerificationEmailAsync(Entities.User user, CancellationToken cancellationToken);
}