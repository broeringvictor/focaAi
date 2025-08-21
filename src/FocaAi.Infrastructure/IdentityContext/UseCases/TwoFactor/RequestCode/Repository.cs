using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.TwoFactor.RequestCode.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.TwoFactor.RequestCode;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<IList<string>> GetValidTwoFactorProvidersAsync(ExtendIdentityUser user)
        => userManager.GetValidTwoFactorProvidersAsync(user);

    public Task<string> GenerateTwoFactorTokenAsync(ExtendIdentityUser user, string provider)
        => userManager.GenerateTwoFactorTokenAsync(user, provider);
}

