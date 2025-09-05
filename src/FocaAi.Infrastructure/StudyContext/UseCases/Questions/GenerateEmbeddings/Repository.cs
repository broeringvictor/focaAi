using FocaAi.Application.StudyContext.Questions.GenerateEmbeddings.Contracts;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.GenerateEmbeddings;

public class Repository : IRepository
{
    private readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Question>> GetQuestionsWithEmbeddingsAsync(int input,
        CancellationToken cancellationToken)
    {
        var batchSize = input is <= 0 or > 200 ? 50 : input;
        var questions = await _context.Questions
            .Where(q => q.VectorEmbedding == null || q.VectorEmbedding.Length != 6144)
            .OrderBy(q => q.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);

        return questions;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}