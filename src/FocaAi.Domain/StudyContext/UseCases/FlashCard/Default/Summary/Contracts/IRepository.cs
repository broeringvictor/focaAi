namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.Summary.Contracts;

public interface IRepository
{
    Task<List<ResponseItem>> GetSummaryAsync(Guid userId, CancellationToken cancellationToken);
}