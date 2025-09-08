using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard.Contracts;

public interface IRepository
{
    Task<ExtendIdentityUser?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(Flashcard card, CancellationToken cancellationToken);
}