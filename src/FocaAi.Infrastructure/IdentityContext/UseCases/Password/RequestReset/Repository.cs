using FocaAi.Application.IdentityContext.UseCases.Password.RequestReset.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Password.RequestReset;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user)
    {
        return userManager.GeneratePasswordResetTokenAsync(user);
    }
}