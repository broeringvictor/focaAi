using FocaAi.Domain.StudyContext.Entities.Flashcards;

namespace FocaAi.Application.StudyContext.FlashCard.Default.DeleteFlashCard.Contracts;

public interface IRepository
{
    Task<Flashcard?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Flashcard card, CancellationToken cancellationToken);
}