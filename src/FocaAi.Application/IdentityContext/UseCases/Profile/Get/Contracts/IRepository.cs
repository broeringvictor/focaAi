using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.IdentityContext.UseCases.Profile.Get.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> FindByNameAsync(string userName);
    Task<IList<string>> GetRolesAsync(ExtendIdentityUser user);
}