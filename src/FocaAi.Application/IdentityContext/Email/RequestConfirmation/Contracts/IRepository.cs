using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Email.RequestConfirmation.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user);
    Task<string> GenerateEmailConfirmationTokenAsync(ExtendIdentityUser user);
}