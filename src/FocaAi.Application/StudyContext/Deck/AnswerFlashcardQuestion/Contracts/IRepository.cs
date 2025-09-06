namespace FocaAi.Application.StudyContext.Deck.AnswerFlashcardQuestion.Contracts;

using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Entities.Questions;

public interface IRepository
{
    Task<Flashcard?> GetFlashcardWithQuestionsAsync(Guid flashcardId, CancellationToken ct);
    Task<Question?> GetQuestionByIdAsync(Guid questionId, CancellationToken ct);
    Task<UserFlashCardProgress?> GetUserFlashcardProgressAsync(Guid userId, Guid flashcardId, CancellationToken ct);
    Task<UserFlashCardProgress?> GetUserFlashcardProgressForUpdateAsync(Guid userId, Guid flashcardId, CancellationToken ct);
    Task<UserQuestionProgress?> GetUserQuestionProgressForUpdateAsync(Guid userId, Guid questionId, CancellationToken ct);
    Task CreateInitialQuestionProgressAsync(ExtendIdentityUser user, Question question, CancellationToken ct);
    Task<ExtendIdentityUser?> GetUserAsync(Guid userId, CancellationToken ct);
    Task CreateInitialProgressAsync(ExtendIdentityUser user, Flashcard flashcard, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
