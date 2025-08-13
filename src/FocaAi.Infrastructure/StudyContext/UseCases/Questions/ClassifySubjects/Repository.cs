using FocaAi.Domain.StudyContext.UseCases.Questions.ClassifySubjects.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed class Repository(AppDbContext db) : IRepository
{
    public Task<List<FocaAi.Domain.StudyContext.Entities.Question>> GetQuestionsWithoutSubjectAsync(int max, CancellationToken ct)
        => db.Questions
            .AsTracking()
            .Where(q => q.SubjectsId == null)
            .OrderBy(q => q.Id)
            .Take(max)
            .ToListAsync(ct);

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
