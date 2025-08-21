using FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.UpdateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    private readonly AppDbContext _context = context;

    public Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.FlashCards.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}