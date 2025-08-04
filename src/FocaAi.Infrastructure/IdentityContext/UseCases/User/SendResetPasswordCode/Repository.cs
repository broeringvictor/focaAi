
using FocaAi.Domain.IdentityContext.UseCases.User.SendResetPasswordCode.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.IdentityContext.UseCases.User.SendResetPasswordCode;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Domain.IdentityContext.Entities.User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken) =>
        await context
            .Users
            .Include(x => x.Email)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email.Address == email, cancellationToken);
    
    public void Update(Domain.IdentityContext.Entities.User user)
    {
        context.Users.Update(user);
        context.SaveChanges();
    }


}