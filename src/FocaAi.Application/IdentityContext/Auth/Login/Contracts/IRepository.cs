using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

// O SignInResult é uma exceção, mas aceitável. Poderíamos criar um DTO customizado para um purismo ainda maior.

namespace FocaAi.Application.IdentityContext.Auth.Login.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByEmailAsync(string email);
    Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user);
    Task<bool> IsLockedOutAsync(ExtendIdentityUser user);
    Task<SignInResult> CheckPasswordSignInAsync(ExtendIdentityUser user, string password, bool isPersistent);
    Task<IList<string>> GetRolesAsync(ExtendIdentityUser user);
    TimeSpan GetDefaultLockoutTimeSpan();

    Task UpdateUserRefreshTokenAsync(string userId, string refreshToken, DateTime expiry);
}