using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Password.PasswordVerifyReset.Contracts;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Password.PasswordVerifyReset;

public class Repository(UserManager<ExtendIdentityUser> userManager) : IRepository
{
    public Task<ExtendIdentityUser?> FindByNameAsync(string userName)
        => userManager.FindByNameAsync(userName);

    public Task<bool> CheckPasswordAsync(ExtendIdentityUser user, string password)
        => userManager.CheckPasswordAsync(user, password);

    public Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword)
        => userManager.ResetPasswordAsync(user, token, newPassword);
}
