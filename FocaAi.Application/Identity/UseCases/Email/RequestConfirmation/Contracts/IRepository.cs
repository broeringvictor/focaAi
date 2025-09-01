using FocaAi.Application.Identity.Entities;

namespace FocaAi.Application.Identity.UseCases.Email.RequestConfirmation.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<bool> IsEmailConfirmedAsync(ApplicationUser user);
    Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user);
}