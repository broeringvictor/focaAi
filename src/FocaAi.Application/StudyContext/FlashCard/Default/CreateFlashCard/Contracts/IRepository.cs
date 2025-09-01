using FocaAi.Domain.IdentityContext.Entities;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(Domain.StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}