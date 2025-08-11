using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard.Contracts;

public interface IRepository
{
    Task<IdentityContext.Entities.User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(StudyContext.Entities.FlashCard card, CancellationToken cancellationToken);
}
