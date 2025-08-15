namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<StudyContext.Entities.FlashCard?> GetByIdAsync(long userId, CancellationToken cancellationToken);
    Task DeleteAsync(StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}
