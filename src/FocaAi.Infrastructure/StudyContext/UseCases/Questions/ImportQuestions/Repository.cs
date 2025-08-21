using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.UseCases.Questions.ImportQuestions.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.ImportQuestions;

public sealed class Repository : IRepository
{
    private readonly AppDbContext _db;
    private readonly Dictionary<string, int> _examNameCache = new(StringComparer.OrdinalIgnoreCase);

    public Repository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsQuestionAsync(string statement, string alternativeA, CancellationToken ct)
    {
        return _db.Set<Question>()
            .AsNoTracking()
            .AnyAsync(q => q.Statement == statement && q.AlternativeA == alternativeA, ct);
    }

    public async Task<int?> ResolveExamIdAsync(int? incomingExamId, string? examName, int? defaultExamId,
        bool ignoreExamIds, bool createExamIfMissing, CancellationToken ct)
    {
        if (ignoreExamIds)
            return null;

        if (incomingExamId.HasValue)
            return incomingExamId.Value;

        if (defaultExamId.HasValue)
            return defaultExamId.Value;

        if (!string.IsNullOrWhiteSpace(examName))
        {
            var key = examName.Trim();
            if (_examNameCache.TryGetValue(key, out var cached))
                return cached;

            var exam = await _db.Set<Exam>().FirstOrDefaultAsync(e => e.Name == key, ct);
            if (exam == null && createExamIfMissing)
            {
                exam = new Exam(key, DateOnly.FromDateTime(DateTime.UtcNow));
                await _db.AddAsync(exam, ct);
                await _db.SaveChangesAsync(ct); // garante Id
            }

            if (exam != null)
            {
                _examNameCache[key] = exam.Id;
                return exam.Id;
            }
        }

        return null;
    }

    public Task AddQuestionAsync(Question question, CancellationToken ct)
    {
        return _db.AddAsync(question, ct).AsTask();
    }

    public async Task<HashSet<LawSubject>> GetExistingSubjectsAsync(List<LawSubject> ids, CancellationToken ct)
    {
        var list = await _db.Set<Subjects>()
            .AsNoTracking()
            .Where(s => ids.Contains(s.AreaDoDireito))
            .Select(s => s.AreaDoDireito)
            .ToListAsync(ct);
        return list.ToHashSet();
    }

    public Task SaveAsync(CancellationToken ct)
    {
        return _db.SaveChangesAsync(ct);
    }
}