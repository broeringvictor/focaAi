

namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;

public interface IService
{
    Task SendVerificationEmailAsync(Entities.User user, CancellationToken cancellationToken);
}