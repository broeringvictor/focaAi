using FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GetByIdFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, Guid userId,
        CancellationToken cancellationToken)
    {
        return await context.FlashCards
            .AsNoTracking()
            .Include(f => f.Questions)
            // .Include(f => f.Images) // Assuming Images is a navigation property in FlashCard
            .FirstOrDefaultAsync(f => f.Id == id && f.userId == userId, cancellationToken);
    }
}