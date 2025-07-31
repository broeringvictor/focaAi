namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;

public interface IRepository
{
    Task<bool> AnyAsync(string email, CancellationToken cancellationToken);
    Task SaveAsync(Entities.User user, CancellationToken cancellationToken);
}