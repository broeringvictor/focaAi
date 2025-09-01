using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Password.Forgot.RequestByEmail.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByEmailAsync(string email);
    Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user);
}