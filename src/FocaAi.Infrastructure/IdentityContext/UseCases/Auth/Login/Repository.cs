using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.IdentityContext.UseCases.Auth.Login.Contracts;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Auth.Login;

public class Repository(
    UserManager<ExtendIdentityUser> userManager,
    SignInManager<ExtendIdentityUser> signInManager,
    IOptions<IdentityOptions> identityOptions)
    : IRepository
{
    public Task<ExtendIdentityUser?> FindByEmailAsync(string email) 
        => userManager.FindByEmailAsync(email);

    public Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user) 
        => userManager.IsEmailConfirmedAsync(user);

    public Task<bool> IsLockedOutAsync(ExtendIdentityUser user)
        => userManager.IsLockedOutAsync(user);

    public async Task<SignInResult> CheckPasswordSignInAsync(ExtendIdentityUser user, string password, bool isPersistent)
    {
        // Garante que não há sessões antigas
        await signInManager.SignOutAsync();
        return await signInManager.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure: true);
    }

    public Task<IList<string>> GetRolesAsync(ExtendIdentityUser user)
        => userManager.GetRolesAsync(user);

    public TimeSpan GetDefaultLockoutTimeSpan()
        => identityOptions.Value.Lockout.DefaultLockoutTimeSpan;

    public async Task UpdateUserRefreshTokenAsync(string userId, string refreshToken, DateTime expiry)
    {
        
        var user = await userManager.FindByIdAsync(userId);

        // 2. Verifica se o usuário foi encontrado para evitar erros.
        if (user is not null)
        {
            // 3. Atribui os novos valores às propriedades do objeto de usuário.
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = expiry;

            // 4. Persiste as alterações no banco de dados.
            await userManager.UpdateAsync(user);
        }
        
    }
}