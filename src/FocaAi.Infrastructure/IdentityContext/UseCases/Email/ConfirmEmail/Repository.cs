using FocaAi.Application.IdentityContext.UseCases.Email.ConfirmEmail.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Email.ConfirmEmail;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return userManager.FindByNameAsync(userName);
    }

    public Task<IdentityResult> ConfirmEmailAsync(ExtendIdentityUser user, string token)
    {
        return userManager.ConfirmEmailAsync(user, token);
    }
}