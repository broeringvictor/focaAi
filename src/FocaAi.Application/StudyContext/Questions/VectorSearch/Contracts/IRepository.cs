using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.Questions.VectorSearch.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Question>
{
    /// <summary>
    ///     Retorna questões com embedding, com filtros opcionais por área e termos.
    /// </summary>
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(
        LawSubject? subjectsId,
        string[]? terms,
        bool matchAllTerms,
        CancellationToken cancellationToken);

    /// <summary>
    ///     Retorna uma questão por Id (se existir) incluindo o embedding.
    /// </summary>
    Task<Question?> GetQuestionByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<List<Guid>> GetQuestionIdsWithEmbeddingsAsync(CancellationToken cancellationToken);
}