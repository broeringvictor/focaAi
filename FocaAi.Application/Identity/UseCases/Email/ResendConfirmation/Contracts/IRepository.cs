namespace FocaAi.Application.Identity.UseCases.Email.ResendConfirmation.Contracts;

public interface IRepository
{
    Task<ApplicationUser?> FindByNameAsync(string userName);
    Task<bool> IsEmailConfirmedAsync(ApplicationUser user);
    Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user);
}