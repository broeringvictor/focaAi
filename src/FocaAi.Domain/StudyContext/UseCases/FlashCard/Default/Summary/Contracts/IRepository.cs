namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.Summary.Contracts;

public interface IRepository
{
    Task<List<ResponseItem>> GetSummaryAsync(long userId, CancellationToken cancellationToken);
}