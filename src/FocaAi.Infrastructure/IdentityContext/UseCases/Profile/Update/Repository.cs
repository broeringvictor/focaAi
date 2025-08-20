using System;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Profile.Update;

public class Repository(UserManager<ExtendIdentityUser> userManager) : FocaAi.Domain.IdentityContext.UseCases.Profile.Update.Contracts.IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public async Task<bool> IsEmailInUseByAnotherAsync(string email, string currentUserName)
    {
        var existing = await userManager.FindByEmailAsync(email);
        return existing is not null && !string.Equals(existing.UserName, currentUserName, StringComparison.OrdinalIgnoreCase);
    }

    public Task<IdentityResult> UpdateAsync(ExtendIdentityUser user)
        => userManager.UpdateAsync(user);
}
