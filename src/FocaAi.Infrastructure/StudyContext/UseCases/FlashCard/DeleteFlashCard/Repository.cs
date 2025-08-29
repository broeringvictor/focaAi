using FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.DeleteFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    private readonly AppDbContext _context = context;

    public Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.FlashCards.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }


    public async Task DeleteAsync(Domain.StudyContext.Entities.FlashCard card, CancellationToken cancellationToken)
    {
        _context.FlashCards.Remove(card);
        await _context.SaveChangesAsync(cancellationToken);
    }
}