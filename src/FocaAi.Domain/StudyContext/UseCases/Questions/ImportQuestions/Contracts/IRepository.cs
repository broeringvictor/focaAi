using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions.Contracts;

public interface IRepository
{
    Task<bool> ExistsQuestionAsync(string statement, string alternativeA, CancellationToken ct);

    Task<int?> ResolveExamIdAsync(int? incomingExamId, string? examName, int? defaultExamId, bool ignoreExamIds,
        bool createExamIfMissing, CancellationToken ct);

    Task AddQuestionAsync(Question question, CancellationToken ct);
    Task<HashSet<LawSubject>> GetExistingSubjectsAsync(List<LawSubject> ids, CancellationToken ct);

    Task SaveAsync(CancellationToken ct);
}