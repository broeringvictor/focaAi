using FocaAi.Application.Identity.Entities;

using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.Identity.UseCases.Password.PasswordVerifyReset.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);
    Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword);
}