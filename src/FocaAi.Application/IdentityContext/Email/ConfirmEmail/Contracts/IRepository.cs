using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.Email.ConfirmEmail.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IdentityResult> ConfirmEmailAsync(ExtendIdentityUser user, string token);
}