using Microsoft.AspNetCore.Identity;
using FocaAi.Application.IdentityContext.UseCases.Password.Forgot.RequestByEmail.Contracts;
using FocaAi.Domain.IdentityContext.Entities;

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