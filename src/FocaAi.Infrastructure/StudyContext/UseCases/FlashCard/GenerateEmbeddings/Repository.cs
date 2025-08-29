using FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.GenerateEmbeddings.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.GenerateEmbeddings;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, long userId,
        CancellationToken cancellationToken)
    {
        return await context.FlashCards
            // .Include(f => f.Images) // Assuming Images is a navigation property in FlashCard
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}