using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.VectorSearch.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.VectorSearch;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<Domain.StudyContext.Entities.FlashCard?> GetFlashCardWithEmbeddingAsync(Guid flashCardId,
        CancellationToken cancellationToken)
    {
        return await context.FlashCards
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == flashCardId && f.VectorEmbedding != null, cancellationToken);
    }

    public async Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken)
    {
        return await context.Questions
            .AsNoTracking()
            .Where(q => q.VectorEmbedding != null)
            .ToListAsync(cancellationToken);
    }
}