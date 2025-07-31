namespace FocaAi.Domain.IdentityContext.UseCases.Authenticate.Contracts;

public interface IRepository
{
    Task<Entities.User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
}