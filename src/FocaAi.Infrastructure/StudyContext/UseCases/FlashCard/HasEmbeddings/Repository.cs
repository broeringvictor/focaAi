using FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.HasEmbeddings.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.HasEmbeddings;

public class Repository(AppDbContext context) : IRepository
{
    public async Task<bool> CheckIfEmbeddingsExistForUserAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        return await context.FlashCards
            // Não precisa de AsNoTracking(), pois AnyAsync não retorna entidades
            .AnyAsync(f => f.Id == id && f.userId == userId && f.HasEmbedding, cancellationToken);
    }
}