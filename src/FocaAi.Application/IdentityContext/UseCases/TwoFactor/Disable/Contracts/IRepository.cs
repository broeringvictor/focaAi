using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.Disable.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IdentityResult> SetTwoFactorEnabledAsync(ExtendIdentityUser user, bool enabled);
}