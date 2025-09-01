using Microsoft.AspNetCore.Identity;
using FocaAi.Application.IdentityContext.UseCases.Password.PasswordVerifyReset.Contracts;
using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Password.PasswordVerifyReset;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    private readonly UserManager<ExtendIdentityUser> _userManager = userManager;

    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
    {
        return _userManager.FindByNameAsync(userName);
    }

    public Task<bool> CheckPasswordAsync(ExtendIdentityUser user, string password)
    {
        return _userManager.CheckPasswordAsync(user, password);
    }

    public Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword)
    {
        return _userManager.ResetPasswordAsync(user, token, newPassword);
    }
}