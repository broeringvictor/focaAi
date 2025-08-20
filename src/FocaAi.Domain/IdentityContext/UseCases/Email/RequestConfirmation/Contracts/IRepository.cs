using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Domain.IdentityContext.UseCases.Email.RequestConfirmation.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user);
}

