using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;
// O SignInResult é uma exceção, mas aceitável. Poderíamos criar um DTO customizado para um purismo ainda maior.

namespace FocaAi.Domain.IdentityContext.UseCases.Auth.Register.Contracts;

public interface IRepository
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> CreateUserAsync(ExtendIdentityUser user, string password, CancellationToken cancellationToken);
    Task AddToRoleAsync(ExtendIdentityUser user, string role, CancellationToken cancellationToken);
    Task<string> GenerateEmailConfirmationTokenAsync(ExtendIdentityUser user);
    

}