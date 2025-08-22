namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Entities.FlashCard card, CancellationToken cancellationToken);
}