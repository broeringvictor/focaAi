using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> VerifyTwoFactorTokenAsync(ExtendIdentityUser user, string provider, string code);
    Task<IdentityResult> SetTwoFactorEnabledAsync(ExtendIdentityUser user, bool enabled);
}

