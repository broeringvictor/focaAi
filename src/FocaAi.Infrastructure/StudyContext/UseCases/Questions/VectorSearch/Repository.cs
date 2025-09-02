using FocaAi.Application.StudyContext.Questions.VectorSearch.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.VectorSearch;

public class Repository : IRepository
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Question?> GetQuestionByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context
            .Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == id && q.VectorEmbedding != null, cancellationToken);
    }

    public Task<List<Guid>> GetQuestionIdsWithEmbeddingsAsync(CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Question>> GetQuestionsWithEmbeddingsAsync(
        LawSubject? subjectsId,
        string[]? terms,
        bool matchAllTerms,
        CancellationToken cancellationToken)
    {
        var query = _context.Questions.AsNoTracking().Where(q => q.VectorEmbedding != null);
        if (subjectsId is not null)
            query = query.Where(q => q.SubjectsId == subjectsId);
        if (terms is { Length: > 0 })
        {
            if (matchAllTerms)
                foreach (var t in terms)
                {
                    var term = t;
                    query = query.Where(q => q.Statement.ToLower().Contains(term));
                }
            else
                query = query.Where(q => terms.Any(t => q.Statement.ToLower().Contains(t)));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken)
    {
        return await _context
            .Questions
            .AsNoTracking()
            .Where(q => q.VectorEmbedding != null)
            .ToListAsync(cancellationToken);
    }
}