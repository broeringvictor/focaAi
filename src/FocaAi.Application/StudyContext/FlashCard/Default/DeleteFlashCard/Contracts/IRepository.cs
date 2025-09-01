namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Domain.StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}