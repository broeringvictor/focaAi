namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Entities.FlashCard card, CancellationToken cancellationToken);
}