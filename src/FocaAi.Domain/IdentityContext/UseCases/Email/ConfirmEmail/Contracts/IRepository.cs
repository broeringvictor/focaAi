using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Domain.IdentityContext.UseCases.Email.ConfirmEmail.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> CheckPasswordAsync(ExtendIdentityUser user, string password);
    Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword);
}
