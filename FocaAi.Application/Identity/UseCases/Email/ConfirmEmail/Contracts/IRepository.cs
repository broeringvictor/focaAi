using FocaAi.Application.Identity.Entities;

using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.Identity.UseCases.Email.ConfirmEmail.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token);
}