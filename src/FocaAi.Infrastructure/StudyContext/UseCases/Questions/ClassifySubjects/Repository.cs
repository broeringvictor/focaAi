using FocaAi.Application.StudyContext.Questions.ClassifySubjects.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.ClassifySubjects;

public sealed class Repository(AppDbContext db) : IRepository
{
    public Task<List<Question>> GetQuestionsWithoutSubjectAsync(int max, CancellationToken ct)
    {
        return db.Questions
            .AsTracking()
            .Where(q => q.SubjectsId == null)
            .OrderBy(q => q.Id)
            .Take(max)
            .ToListAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct)
    {
        return db.SaveChangesAsync(ct);
    }
}