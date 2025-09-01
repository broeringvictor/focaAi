// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Infrastructure\IdentityContext\UseCases\Account\Lock\Repository.cs

using FocaAi.Application.IdentityContext.UseCases.Account.Lock.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Account.Lock;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<IdentityResult> LockUntilAsync(ExtendIdentityUser user, DateTimeOffset lockoutEnd)
    {
        return userManager.SetLockoutEndDateAsync(user, lockoutEnd);
    }
}