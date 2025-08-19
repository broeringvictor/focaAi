namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Contracts;

public interface IRepository
{
    Task<IdentityContext.Entities.ExtendIdentityUser?> GetUserByIdAsync(long userId, CancellationToken cancellationToken);
    Task SaveAsync(StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}
