using FocaAi.Domain.StudyContext.Entities.Flashcards;

namespace FocaAi.Application.StudyContext.FlashCard.Default.Summary.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Flashcard>
{
    Task<List<ResponseItem>> GetSummaryAsync(Guid userId, CancellationToken cancellationToken);
}