using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByEmailAsync(string email);
    Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user);
}