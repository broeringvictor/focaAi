using FocaAi.Domain.StudyContext.Entities.Flashcards;

namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Flashcard>
{
    Task<Flashcard?> GetByIdAsync(Guid id, Guid? userId, CancellationToken cancellationToken);

    Task AddFlashcardQuestionsAsync(Flashcard card, List<Guid> questionsList,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}