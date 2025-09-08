using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.Profile.Get.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IList<string>> GetRolesAsync(ExtendIdentityUser user);
}