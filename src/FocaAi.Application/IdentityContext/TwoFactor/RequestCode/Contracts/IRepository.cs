using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.TwoFactor.RequestCode.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IList<string>> GetValidTwoFactorProvidersAsync(ExtendIdentityUser user);
    Task<string> GenerateTwoFactorTokenAsync(ExtendIdentityUser user, string provider);
}