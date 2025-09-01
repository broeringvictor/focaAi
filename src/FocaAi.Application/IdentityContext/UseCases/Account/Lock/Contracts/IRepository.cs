// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\Lock\Contracts\IRepository.cs

using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.UseCases.Account.Lock.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IdentityResult> LockUntilAsync(ExtendIdentityUser user, DateTimeOffset lockoutEnd);
}