using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.TwoFactor.Verify.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> VerifyTwoFactorTokenAsync(ExtendIdentityUser user, string provider, string code);
    Task<IdentityResult> SetTwoFactorEnabledAsync(ExtendIdentityUser user, bool enabled);
}