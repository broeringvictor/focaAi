using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Email.RequestConfirmation.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Email.RequestConfirmation;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user)
    {
        return userManager.IsEmailConfirmedAsync(user);
    }

    public Task<string> GenerateEmailConfirmationTokenAsync(ExtendIdentityUser user)
    {
        return userManager.GenerateEmailConfirmationTokenAsync(user);
    }
}