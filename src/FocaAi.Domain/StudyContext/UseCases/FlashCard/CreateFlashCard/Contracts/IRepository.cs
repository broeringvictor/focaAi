namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard.Contracts;

public interface IRepository
{
    Task<IdentityContext.Entities.User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}
