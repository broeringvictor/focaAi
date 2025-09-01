namespace FocaAi.Application.StudyContext.FlashCard.Save.SaveQuestions.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, Guid? userId, CancellationToken cancellationToken);

    Task AddFlashcardQuestionsAsync(Domain.StudyContext.Entities.FlashCard card, List<Guid> questionsList,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}