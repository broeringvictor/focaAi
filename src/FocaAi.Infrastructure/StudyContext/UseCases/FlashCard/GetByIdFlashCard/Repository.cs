using FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GetByIdFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Flashcard?> GetByIdAsync(Guid id, Guid userId,
        CancellationToken cancellationToken)
    {
        return await context.FlashCards
            .AsNoTracking()
            .Include(f => f.Questions)
            // .Include(f => f.Images) // Assuming Images is a navigation property in Flashcard
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
    }
}