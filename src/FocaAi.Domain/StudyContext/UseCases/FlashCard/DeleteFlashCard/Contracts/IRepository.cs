namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetByIdAsync(long userId, CancellationToken cancellationToken);
    Task DeleteAsync(Entities.FlashCard card, CancellationToken cancellationToken);
}