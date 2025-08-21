using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Tokens.Revoke.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Tokens.Revoke;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public async Task<bool> ClearRefreshTokenAsync(ExtendIdentityUser user)
    {
        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        var result = await userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}