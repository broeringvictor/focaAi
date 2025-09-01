using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.Profile.Update.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> IsEmailInUseByAnotherAsync(string email, string currentUserName);
    Task<IdentityResult> UpdateAsync(ExtendIdentityUser user);
}