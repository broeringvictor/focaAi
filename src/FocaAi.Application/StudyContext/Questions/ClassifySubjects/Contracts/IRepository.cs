using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Application.StudyContext.Questions.ClassifySubjects.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Question>
{
    Task<List<Question>> GetQuestionsWithoutSubjectAsync(int max, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}