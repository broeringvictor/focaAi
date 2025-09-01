using Microsoft.AspNetCore.Identity;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Application.IdentityContext.UseCases.Profile.Get.Contracts;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Profile.Get;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<IList<string>> GetRolesAsync(ExtendIdentityUser user)
    {
        return userManager.GetRolesAsync(user);
    }
}