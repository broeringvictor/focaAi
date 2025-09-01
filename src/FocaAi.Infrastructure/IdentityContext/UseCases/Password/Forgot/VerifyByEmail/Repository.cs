using Microsoft.AspNetCore.Identity;
using FocaAi.Application.IdentityContext.UseCases.Password.Forgot.VerifyByEmail.Contracts;
using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Password.Forgot.VerifyByEmail;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByEmailAsync(string email)
    {
        return userManager.FindByEmailAsync(email);
    }

    public Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword)
    {
        return userManager.ResetPasswordAsync(user, token, newPassword);
    }
}