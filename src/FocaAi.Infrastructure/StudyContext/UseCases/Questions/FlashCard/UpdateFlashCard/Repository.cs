using FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    private readonly AppDbContext _context = context;

    public Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _context.FlashCards.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken)
        => _context.SaveChangesAsync(cancellationToken);
}
