using FocaAi.Application.Identity.Entities;

using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.Identity.UseCases.TwoFactor.Verify.Contracts;

public interface IRepository
{
    Task<IdentityUser?> FindByNameAsync(string userName);
    Task<bool> VerifyTwoFactorTokenAsync(ApplicationUser user, string provider, string code);
    Task<IdentityResult> SetTwoFactorEnabledAsync(ApplicationUser user, bool enabled);
}