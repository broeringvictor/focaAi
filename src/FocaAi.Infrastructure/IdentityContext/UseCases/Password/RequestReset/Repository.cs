using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Password.RequestReset.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Password.RequestReset;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user)
        => userManager.GeneratePasswordResetTokenAsync(user);
}

