namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Flashcard>
{
    Task<Domain.StudyContext.Entities.Flashcard?> GetByIdAsync(Guid id, Guid? userId, CancellationToken cancellationToken);

    Task AddFlashcardQuestionsAsync(Domain.StudyContext.Entities.Flashcard card, List<Guid> questionsList,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}