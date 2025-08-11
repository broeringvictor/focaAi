namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}
