using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Verify.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.TwoFactor.Verify;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<bool> VerifyTwoFactorTokenAsync(ExtendIdentityUser user, string provider, string code)
        => userManager.VerifyTwoFactorTokenAsync(user, provider, code);

    public Task<IdentityResult> SetTwoFactorEnabledAsync(ExtendIdentityUser user, bool enabled)
        => userManager.SetTwoFactorEnabledAsync(user, enabled);
}

