using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Application.StudyContext.Deck.StudyFlashcard.Contracts;

/// <summary>
/// Repositório específico para o caso de uso de estudar um flashcard.
/// </summary>
public interface IRepository
{
    Task<Flashcard?> GetFlashcardWithQuestionsAsync(Guid flashcardId, CancellationToken cancellationToken);
    Task<UserFlashCardProgress?> GetUserFlashcardProgressAsync(Guid userId, Guid flashcardId, CancellationToken cancellationToken);
    Task CreateInitialFlashcardProgressAsync(ExtendIdentityUser user, Flashcard flashcard, CancellationToken cancellationToken);
    Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}