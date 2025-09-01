using Microsoft.AspNetCore.Identity;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Application.IdentityContext.UseCases.TwoFactor.Disable.Contracts;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.TwoFactor.Disable;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<IdentityResult> SetTwoFactorEnabledAsync(ExtendIdentityUser user, bool enabled)
    {
        return userManager.SetTwoFactorEnabledAsync(user, enabled);
    }
}