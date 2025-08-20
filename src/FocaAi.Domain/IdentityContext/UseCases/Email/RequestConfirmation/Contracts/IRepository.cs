using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Domain.IdentityContext.UseCases.Email.RequestConfirmation.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user);
    Task<string> GenerateEmailConfirmationTokenAsync(ExtendIdentityUser user);
}
