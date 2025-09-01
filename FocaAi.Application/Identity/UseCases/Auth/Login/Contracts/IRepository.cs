using FocaAi.Domain.IdentityContext.Entities;

// O SignInResult é uma exceção, mas aceitável. Poderíamos criar um DTO customizado para um purismo ainda maior.

namespace FocaAi.Application.Identity.UseCases.Auth.Login.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<bool> IsEmailConfirmedAsync(ApplicationUser user);
    Task<bool> IsLockedOutAsync(ApplicationUser user);
    Task<SignInResult> CheckPasswordSignInAsync(ApplicationUser user, string password, bool isPersistent);
    Task<IList<string>> GetRolesAsync(ApplicationUser user);
    TimeSpan GetDefaultLockoutTimeSpan();

    Task UpdateUserRefreshTokenAsync(string UserId, string refreshToken, DateTime expiry);
}