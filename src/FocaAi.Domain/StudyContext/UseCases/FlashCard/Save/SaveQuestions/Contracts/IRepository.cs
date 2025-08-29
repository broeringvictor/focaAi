namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Save.SaveQuestions.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetByIdAsync(Guid id, long userId, CancellationToken cancellationToken);

    Task AddFlashcardQuestionsAsync(Entities.FlashCard card, List<Guid> questionsList,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}