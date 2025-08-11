using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Contracts;

public interface IRepository
{

    /// <summary>
    /// Retorna questões com embedding, com filtros opcionais por área e termos.
    /// </summary>
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(
        Guid? subjectsId,
        string[]? terms,
        bool matchAllTerms,
        CancellationToken cancellationToken);

    /// <summary>
    /// Retorna uma questão por Id (se existir) incluindo o embedding.
    /// </summary>
    Task<Question?> GetQuestionByIdAsync(Guid id, CancellationToken cancellationToken);
}