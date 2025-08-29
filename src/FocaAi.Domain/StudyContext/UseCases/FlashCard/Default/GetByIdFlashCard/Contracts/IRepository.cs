namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetByIdAsync(Guid id, long userId, CancellationToken cancellationToken);
}