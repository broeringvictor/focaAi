using System.Collections.Generic;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Profile.Get;

public class Repository(UserManager<ExtendIdentityUser> userManager) : FocaAi.Domain.IdentityContext.UseCases.Profile.Get.Contracts.IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<IList<string>> GetRolesAsync(ExtendIdentityUser user)
        => userManager.GetRolesAsync(user);
}
