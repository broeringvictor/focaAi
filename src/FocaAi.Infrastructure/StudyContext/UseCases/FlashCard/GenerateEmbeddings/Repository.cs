using FocaAi.Application.StudyContext.FlashCard.IA.GenerateEmbeddings.Contracts;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GenerateEmbeddings;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Flashcard?> GetByIdAsync(Guid id, Guid userId,
        CancellationToken cancellationToken)
    {
        return await context.FlashCards
            // .Include(f => f.Images) // Assuming Images is a navigation property in Flashcard
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}