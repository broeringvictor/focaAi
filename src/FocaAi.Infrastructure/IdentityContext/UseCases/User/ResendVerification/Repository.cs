using FocaAi.Domain.IdentityContext.UseCases.User.EmailVerification.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.User.ResendVerification;

public class Repository(AppDbContext context) : IRepository, Domain.IdentityContext.UseCases.User.ResendVerification.Contracts.IRepository
{
    public async Task<Domain.IdentityContext.Entities.User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken) =>
        await context
            .Users
            .Include(x => x.Email)
            .ThenInclude(e => e.Verification)
            .FirstOrDefaultAsync(x => x.Email.Address == email, cancellationToken);

    public void Update(Domain.IdentityContext.Entities.User user)
    {
         context.Users.Update(user);
         context.SaveChanges();
    }
}