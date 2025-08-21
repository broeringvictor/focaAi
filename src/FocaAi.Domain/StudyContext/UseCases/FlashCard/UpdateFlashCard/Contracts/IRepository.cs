namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}