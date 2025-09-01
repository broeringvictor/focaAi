using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.Password.Forgot.VerifyByEmail.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByEmailAsync(string email);
    Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword);
}