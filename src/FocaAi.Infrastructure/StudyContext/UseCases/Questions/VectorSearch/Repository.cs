using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.VectorSearch;

public class Repository : IRepository
{
    private readonly AppDbContext _context;
    public Repository(AppDbContext context) => _context = context;

    public async Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken)
        => await _context
            .Questions
            .AsNoTracking()
            .Where(q => q.VectorEmbedding != null)
            .ToListAsync(cancellationToken);

    public async Task<Question?> GetQuestionByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _context
            .Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == id && q.VectorEmbedding != null, cancellationToken);
}
