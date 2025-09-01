using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.Password.PasswordVerifyReset.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> CheckPasswordAsync(ExtendIdentityUser user, string password);
    Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword);
}