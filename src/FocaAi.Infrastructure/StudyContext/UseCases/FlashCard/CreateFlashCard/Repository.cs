using FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.CreateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return context.Users?.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)!;
    }

    public async Task SaveAsync(Flashcard card, CancellationToken cancellationToken)
    {
        await context.FlashCards.AddAsync(card, cancellationToken);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("Erro de persistência de Flashcard", ex);
        }
    }
}