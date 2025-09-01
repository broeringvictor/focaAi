using Microsoft.AspNetCore.Identity;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Application.IdentityContext.UseCases.TwoFactor.RequestCode.Contracts;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.TwoFactor.RequestCode;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<IList<string>> GetValidTwoFactorProvidersAsync(ExtendIdentityUser user)
    {
        return userManager.GetValidTwoFactorProvidersAsync(user);
    }

    public Task<string> GenerateTwoFactorTokenAsync(ExtendIdentityUser user, string provider)
    {
        return userManager.GenerateTwoFactorTokenAsync(user, provider);
    }
}