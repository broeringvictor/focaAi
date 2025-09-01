// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Infrastructure\IdentityContext\UseCases\Account\RequestUnlock\Repository.cs

using FocaAi.Application.IdentityContext.UseCases.Account.RequestUnlock.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Account.RequestUnlock;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<string> GenerateUnlockTokenAsync(ExtendIdentityUser user)
    {
        return userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultProvider, "Default");
    }
}