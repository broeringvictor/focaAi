namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}