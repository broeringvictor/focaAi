using Microsoft.AspNetCore.Identity;
using FocaAi.Application.IdentityContext.UseCases.Email.ResendConfirmation.Contracts;
using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Email.ResendConfirmation;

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