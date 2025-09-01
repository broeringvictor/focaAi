using FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard.Contracts;
using FocaAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FocaAi.Infrastructure.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public class Repository(AppDbContext context) : IRepository
{
    public Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAndOwnerAsync(Guid id,
        Guid? ownerId, // Mantendo o tipo Guid conforme a interface IRepository
        CancellationToken cancellationToken
    )
    {
        // CORREÇÃO: Adicionada a condição para verificar também o ID do proprietário.
        return context.FlashCards
            .FirstOrDefaultAsync(f => f.Id == id && Equals(f.userId, ownerId), cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}