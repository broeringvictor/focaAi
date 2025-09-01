using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.UseCases.TwoFactor.RequestCode.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IList<string>> GetValidTwoFactorProvidersAsync(ExtendIdentityUser user);
    Task<string> GenerateTwoFactorTokenAsync(ExtendIdentityUser user, string provider);
}