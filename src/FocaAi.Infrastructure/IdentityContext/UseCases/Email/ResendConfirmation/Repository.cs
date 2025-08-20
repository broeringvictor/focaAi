using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Email.ResendConfirmation.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Email.ResendConfirmation;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user)
        => userManager.IsEmailConfirmedAsync(user);

    public Task<string> GenerateEmailConfirmationTokenAsync(ExtendIdentityUser user)
        => userManager.GenerateEmailConfirmationTokenAsync(user);
}

