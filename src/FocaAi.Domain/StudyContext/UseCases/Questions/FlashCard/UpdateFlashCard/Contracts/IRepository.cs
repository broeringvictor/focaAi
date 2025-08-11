namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard.Contracts;

public interface IRepository
{
    Task<StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
