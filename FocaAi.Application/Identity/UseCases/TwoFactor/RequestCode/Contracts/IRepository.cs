using FocaAi.Application.Identity.Entities;

namespace FocaAi.Application.Identity.UseCases.TwoFactor.RequestCode.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<IList<string>> GetValidTwoFactorProvidersAsync(ApplicationUser user);
    Task<string> GenerateTwoFactorTokenAsync(ApplicationUser user, string provider);
}