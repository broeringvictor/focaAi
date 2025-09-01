// filepath: c:\Users\User\RiderProjects\project\src\FocaAi.Domain\IdentityContext\UseCases\Account\RequestUnlock\Contracts\IRepository.cs

using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.UseCases.Account.RequestUnlock.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<string> GenerateUnlockTokenAsync(ExtendIdentityUser user);
}