namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Flashcard>
{
    Task<Domain.StudyContext.Entities.Flashcard?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}