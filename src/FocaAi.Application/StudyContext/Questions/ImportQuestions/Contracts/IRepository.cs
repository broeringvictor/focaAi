using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Application.StudyContext.Questions.ImportQuestions.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Question>
{
    Task<bool> ExistsQuestionAsync(string statement, string alternativeA, CancellationToken ct);

    Task<int?> ResolveExamIdAsync(int? incomingExamId, string? examName, int? defaultExamId, bool ignoreExamIds,
        bool createExamIfMissing, CancellationToken ct);

    Task AddQuestionAsync(Question question, CancellationToken ct);

    Task SaveAsync(CancellationToken ct);
}