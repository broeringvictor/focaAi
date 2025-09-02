using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Application.StudyContext.Questions.ClassifySubjects.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Question>
{
    Task<List<Question>> GetQuestionsWithoutSubjectAsync(int max, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}