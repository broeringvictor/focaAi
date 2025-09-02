namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.Flashcard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Domain.StudyContext.Entities.Flashcard card, CancellationToken cancellationToken);
}