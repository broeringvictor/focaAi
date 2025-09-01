using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Tokens.Revoke.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> ClearRefreshTokenAsync(ExtendIdentityUser user);
}