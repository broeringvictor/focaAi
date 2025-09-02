namespace FocaAi.Application.StudyContext.FlashCard.Default.Summary.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Flashcard>
{
    Task<List<ResponseItem>> GetSummaryAsync(Guid userId, CancellationToken cancellationToken);
}