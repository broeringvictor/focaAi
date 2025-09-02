namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.Flashcard?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}