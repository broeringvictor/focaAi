using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects.Contracts;

public interface IRepository
{
    Task<List<Question>> GetQuestionsWithoutSubjectAsync(int max, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
