using FocaAi.Domain.StudyContext.Entities.Flashcards;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Flashcard>
{
    Task<Flashcard?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}