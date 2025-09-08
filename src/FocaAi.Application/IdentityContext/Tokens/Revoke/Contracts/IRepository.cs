using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Tokens.Revoke.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> ClearRefreshTokenAsync(ExtendIdentityUser user);
}