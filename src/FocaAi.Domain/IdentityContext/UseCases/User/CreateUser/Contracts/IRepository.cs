namespace FocaAi.Domain.IdentityContext.UseCases.User.CreateUser.Contracts;

public interface IRepository
{
    Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
}