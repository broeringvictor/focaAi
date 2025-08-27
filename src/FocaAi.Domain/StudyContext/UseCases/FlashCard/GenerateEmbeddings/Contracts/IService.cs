namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Contracts;

public interface IService
{
    Task<List<float[]?>?> CreateEmbeddingsBatchAsync(List<string> inputs, CancellationToken cancellationToken);
}