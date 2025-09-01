using FocaAi.Application.IdentityContext.UseCases.Auth.Login.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Auth.Login;

public class Repository(
    UserManager<ExtendIdentityUser> userManager,
    SignInManager<ExtendIdentityUser> signInManager,
    IOptions<IdentityOptions> identityOptions)
    : IRepository
{
    public Task<ExtendIdentityUser?> FindByEmailAsync(string email)
    {
        return userManager.FindByEmailAsync(email);
    }

    public Task<bool> IsEmailConfirmedAsync(ExtendIdentityUser user)
    {
        return userManager.IsEmailConfirmedAsync(user);
    }

    public Task<bool> IsLockedOutAsync(ExtendIdentityUser user)
    {
        return userManager.IsLockedOutAsync(user);
    }

    public async Task<SignInResult> CheckPasswordSignInAsync(ExtendIdentityUser user, string password,
        bool isPersistent)
    {
        // Garante que não há sessões antigas
        await signInManager.SignOutAsync();
        return await signInManager.PasswordSignInAsync(user, password, isPersistent, true);
    }

    public Task<IList<string>> GetRolesAsync(ExtendIdentityUser user)
    {
        return userManager.GetRolesAsync(user);
    }

    public TimeSpan GetDefaultLockoutTimeSpan()
    {
        return identityOptions.Value.Lockout.DefaultLockoutTimeSpan;
    }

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