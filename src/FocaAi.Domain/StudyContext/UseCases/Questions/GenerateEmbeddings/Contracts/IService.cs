namespace FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Contracts;

public interface IService
{
    Task<float[]?> CreateEmbeddingAsync(string input, CancellationToken cancellationToken);
}