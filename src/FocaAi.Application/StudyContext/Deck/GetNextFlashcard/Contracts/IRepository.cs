namespace FocaAi.Application.StudyContext.Deck.GetNextFlashcard.Contracts;

using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;

public interface IRepository
{
    Task<UserFlashCardProgress?> GetNextDueFlashcardAsync(Guid userId, LawSubject? subject, DateTime today, CancellationToken ct);
    Task<UserFlashCardProgress?> GetEarliestUpcomingFlashcardAsync(Guid userId, LawSubject? subject, DateTime today, CancellationToken ct);
    Task<Flashcard?> GetFlashcardByIdWithQuestionsAsync(Guid flashcardId, CancellationToken ct);
    Task<Flashcard?> GetFirstNewFlashcardAsync(Guid userId, LawSubject? subject, CancellationToken ct);
    Task<ExtendIdentityUser?> GetUserAsync(Guid userId, CancellationToken ct);
    Task CreateInitialProgressAsync(ExtendIdentityUser user, Flashcard flashcard, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
