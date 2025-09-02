// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\VerifyUnlock\Contracts\IRepository.cs

using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.Account.VerifyUnlock.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<bool> VerifyUnlockTokenAsync(ExtendIdentityUser user, string token);
    Task<IdentityResult> UnlockAsync(ExtendIdentityUser user);
}