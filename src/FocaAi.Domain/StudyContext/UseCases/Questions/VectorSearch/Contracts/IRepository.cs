using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Contracts;

public interface IRepository
{
    /// <summary>
    /// Retorna todas as questões que possuem embedding vetorial persistida.
    /// </summary>
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Retorna uma questão por Id (se existir) incluindo o embedding.
    /// </summary>
    Task<Question?> GetQuestionByIdAsync(Guid id, CancellationToken cancellationToken);
}