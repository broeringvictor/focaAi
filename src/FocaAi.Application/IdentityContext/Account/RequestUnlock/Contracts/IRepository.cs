using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Account.RequestUnlock.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<string> GenerateUnlockTokenAsync(ExtendIdentityUser user);
}