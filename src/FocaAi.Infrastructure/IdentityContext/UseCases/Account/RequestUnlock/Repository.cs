// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Infrastructure\IdentityContext\UseCases\Account\RequestUnlock\Repository.cs
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Account.RequestUnlock.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Account.RequestUnlock;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<string> GenerateUnlockTokenAsync(ExtendIdentityUser user)
        => userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultProvider, "Default");
}

