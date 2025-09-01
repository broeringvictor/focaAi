namespace FocaAi.Application.StudyContext.FlashCard.IA.HasEmbeddings.Contracts;

public interface IRepository
{
    Task<bool> CheckIfEmbeddingsExistForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken);
}