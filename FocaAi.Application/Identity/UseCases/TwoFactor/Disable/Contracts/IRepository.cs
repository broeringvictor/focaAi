using FocaAi.Application.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.Identity.UseCases.TwoFactor.Disable.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<IdentityResult> SetTwoFactorEnabledAsync(ApplicationUser user, bool enabled);
}