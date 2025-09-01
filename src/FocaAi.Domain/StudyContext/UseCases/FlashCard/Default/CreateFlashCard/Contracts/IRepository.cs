using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(Entities.FlashCard card, CancellationToken cancellationToken);
}