using FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.UpdateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.FlashCards.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}