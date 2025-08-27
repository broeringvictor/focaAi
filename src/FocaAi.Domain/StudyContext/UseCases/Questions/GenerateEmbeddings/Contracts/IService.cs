namespace FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Contracts;

public interface IService
{
    public Task<List<float[]?>?> CreateEmbeddingsBatchAsync(List<string> inputs,
        CancellationToken cancellationToken);
}