using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.Profile.Update.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> IsEmailInUseByAnotherAsync(string email, string currentUserName);
    Task<IdentityResult> UpdateAsync(ExtendIdentityUser user);
}