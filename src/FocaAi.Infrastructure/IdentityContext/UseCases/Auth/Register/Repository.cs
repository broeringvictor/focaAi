using FocaAi.Application.IdentityContext.UseCases.Auth.Register.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.Auth.Register;

public class Repository : IRepository
{
    private readonly UserManager<ExtendIdentityUser> _userManager;

    public Repository(UserManager<ExtendIdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _userManager.Users.AnyAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<bool> CreateUserAsync(ExtendIdentityUser user, string password,
        CancellationToken cancellationToken)
    {
        var result = await _userManager.CreateAsync(user, password);
        return result.Succeeded;
    }

    public async Task AddToRoleAsync(ExtendIdentityUser user, string role, CancellationToken cancellationToken)
    {
        await _userManager.AddToRoleAsync(user, role);
    }

    public async Task<string> GenerateEmailConfirmationTokenAsync(ExtendIdentityUser user)
    {
        return await _userManager.GenerateEmailConfirmationTokenAsync(user);
    }
}