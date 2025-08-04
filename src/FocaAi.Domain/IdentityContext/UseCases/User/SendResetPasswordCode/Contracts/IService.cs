

namespace FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts;

public interface IService
{
    Task SendVerificationEmailAsync(Entities.User user, CancellationToken cancellationToken);
}