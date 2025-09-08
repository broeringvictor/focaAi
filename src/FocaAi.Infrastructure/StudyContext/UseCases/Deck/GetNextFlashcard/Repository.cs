using FocaAi.Application.StudyContext.Deck.GetNextFlashcard.Contracts;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Deck.GetNextFlashcard;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<UserFlashCardProgress?> GetNextDueFlashcardAsync(Guid userId, LawSubject? subject, DateTime today, CancellationToken ct)
    {
        var query = context.UserFlashCardProgresses
            .Include(p => p.Flashcard)
            .Where(p => p.UserId == userId && p.Progress.NextReviewDate <= today);
        if (subject.HasValue)
            query = query.Where(p => p.Flashcard.SubjectsId == subject.Value);
        return await query
            .OrderBy(p => p.Progress.NextReviewDate)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<UserFlashCardProgress?> GetEarliestUpcomingFlashcardAsync(Guid userId, LawSubject? subject, DateTime today, CancellationToken ct)
    {
        var query = context.UserFlashCardProgresses
            .Include(p => p.Flashcard)
            .Where(p => p.UserId == userId && p.Progress.NextReviewDate > today);
        if (subject.HasValue)
            query = query.Where(p => p.Flashcard.SubjectsId == subject.Value);
        return await query
            .OrderBy(p => p.Progress.NextReviewDate)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Flashcard?> GetFlashcardByIdWithQuestionsAsync(Guid flashcardId, CancellationToken ct)
        => await context.FlashCards
            .Include(f => f.Questions)
            .FirstOrDefaultAsync(f => f.Id == flashcardId, ct);

    public async Task<Flashcard?> GetFirstNewFlashcardAsync(Guid userId, LawSubject? subject, CancellationToken ct)
    {
        var query = context.FlashCards
            .Include(f => f.Questions)
            .Where(f => f.UserId == userId && !context.UserFlashCardProgresses.Any(p => p.UserId == userId && p.FlashCardId == f.Id));
        if (subject.HasValue)
            query = query.Where(f => f.SubjectsId == subject.Value);
        return await query
            .OrderBy(f => f.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<ExtendIdentityUser?> GetUserAsync(Guid userId, CancellationToken ct)
        => await context.Users.FindAsync(new object[] { userId }, cancellationToken: ct);

    public async Task CreateInitialProgressAsync(ExtendIdentityUser user, Flashcard flashcard, CancellationToken ct)
    {
        var progress = new UserFlashCardProgress(user, flashcard);
        await context.UserFlashCardProgresses.AddAsync(progress, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct) => await context.SaveChangesAsync(ct);
}
