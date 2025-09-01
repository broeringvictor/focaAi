using FocaAi.Application.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.Identity.UseCases.Password.Forgot.VerifyByEmail.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword);
}