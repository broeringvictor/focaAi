using FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.DeleteFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    private readonly AppDbContext _context = context;

    public Task<Flashcard?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.FlashCards.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }


    public async Task DeleteAsync(Flashcard card, CancellationToken cancellationToken)
    {
        _context.FlashCards.Remove(card);
        await _context.SaveChangesAsync(cancellationToken);
    }
}