namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary.Contracts;

public interface IRepository
{
    Task<List<ResponseItem>> GetSummaryAsync(long userId, CancellationToken cancellationToken);
}
