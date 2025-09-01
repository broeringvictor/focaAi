using Microsoft.AspNetCore.Identity;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Application.IdentityContext.UseCases.Tokens.Revoke.Contracts;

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