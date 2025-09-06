using FocaAi.Application.StudyContext.Deck.StudyFlashcard.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Deck.StudyFlashcard;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Flashcard?> GetFlashcardWithQuestionsAsync(Guid flashcardId, CancellationToken cancellationToken)
        => await context.FlashCards
            .Include(f => f.Questions)
            .FirstOrDefaultAsync(f => f.Id == flashcardId, cancellationToken);

    public async Task<UserFlashCardProgress?> GetUserFlashcardProgressAsync(Guid userId, Guid flashcardId, CancellationToken cancellationToken)
        => await context.UserFlashCardProgresses
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId && p.FlashCardId == flashcardId, cancellationToken);

    public async Task CreateInitialFlashcardProgressAsync(ExtendIdentityUser user, Flashcard flashcard, CancellationToken cancellationToken)
    {
        var progress = new UserFlashCardProgress(user, flashcard);
        await context.UserFlashCardProgresses.AddAsync(progress, cancellationToken);
    }

    public async Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        => await context.Users.FindAsync(new object[] { userId }, cancellationToken: cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await context.SaveChangesAsync(cancellationToken);
}

