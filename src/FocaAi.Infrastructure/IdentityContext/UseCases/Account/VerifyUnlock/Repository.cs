// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Infrastructure\IdentityContext\UseCases\Account\VerifyUnlock\Repository.cs

using FocaAi.Application.IdentityContext.UseCases.Account.VerifyUnlock.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Account.VerifyUnlock;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<bool> VerifyUnlockTokenAsync(ExtendIdentityUser user, string token)
    {
        return userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultProvider, "Default", token);
    }

    public Task<IdentityResult> UnlockAsync(ExtendIdentityUser user)
    {
        return userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow);
    }
}