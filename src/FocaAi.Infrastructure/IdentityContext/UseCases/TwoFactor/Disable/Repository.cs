using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.TwoFactor.Disable.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.TwoFactor.Disable;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<IdentityResult> SetTwoFactorEnabledAsync(ExtendIdentityUser user, bool enabled)
        => userManager.SetTwoFactorEnabledAsync(user, enabled);
}

