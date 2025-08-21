using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.RequestByEmail.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Password.Forgot.RequestByEmail;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByEmailAsync(string email)
    {
        return userManager.FindByEmailAsync(email);
    }

    public Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user)
    {
        return userManager.GeneratePasswordResetTokenAsync(user);
    }
}