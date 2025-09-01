using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.CreateFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return context.Users?.FirstOrDefaultAsync<ExtendIdentityUser>(u => u.Id == userId, cancellationToken);
    }

    public async Task SaveAsync(Domain.StudyContext.Entities.FlashCard card, CancellationToken cancellationToken)
    {
        if (card.SubjectsId.HasValue)
        {
            var exists = await context.Subjects.AnyAsync(
                s => s.AreaDoDireito == card.SubjectsId.Value, cancellationToken);
            if (!exists)
                throw new InvalidOperationException("SubjectsId inválido");
        }

        await context.FlashCards.AddAsync(card, cancellationToken);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Encapsulate for handler to transform into appropriate error message
            throw new Exception("Erro de persistência de FlashCard", ex);
        }
    }
}