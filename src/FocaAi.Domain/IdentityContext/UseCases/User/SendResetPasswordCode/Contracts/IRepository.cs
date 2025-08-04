namespace FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts;

public interface IRepository
{
    Task<Entities.User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
    void Update(Domain.IdentityContext.Entities.User user);
}