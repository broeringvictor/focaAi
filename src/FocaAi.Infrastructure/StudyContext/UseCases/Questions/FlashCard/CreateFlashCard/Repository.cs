using FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    private readonly AppDbContext _context = context;

    public Task<Domain.IdentityContext.Entities.User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        => _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task SaveAsync(Domain.StudyContext.Entities.FlashCard card, CancellationToken cancellationToken)
    {
        await _context.FlashCards.AddAsync(card, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
