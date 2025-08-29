namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.HasEmbeddings.Contracts;

public interface IRepository
{
    Task<bool> CheckIfEmbeddingsExistForUserAsync(Guid id, long userId, CancellationToken cancellationToken);
}