using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Password.RequestReset.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user);
}