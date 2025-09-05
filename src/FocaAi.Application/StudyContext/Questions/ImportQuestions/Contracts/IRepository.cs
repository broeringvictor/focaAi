using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Application.StudyContext.Questions.ImportQuestions.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Question>
{
    Task<bool> ExistsQuestionAsync(string statement, string alternativeA, CancellationToken ct);

    Task<int?> ResolveExamIdAsync(int? incomingExamId, string? examName, int? defaultExamId, bool ignoreExamIds,
        bool createExamIfMissing, CancellationToken ct);

    Task AddQuestionAsync(Question question, CancellationToken ct);

    Task SaveAsync(CancellationToken ct);
}