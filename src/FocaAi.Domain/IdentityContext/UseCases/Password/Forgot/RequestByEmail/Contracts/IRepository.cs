using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Domain.IdentityContext.UseCases.Password.Forgot.RequestByEmail.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByEmailAsync(string email);
    Task<string> GeneratePasswordResetTokenAsync(ExtendIdentityUser user);
}

