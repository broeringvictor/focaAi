using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetByIdFlashCard.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetByIdAsync(Guid id, long userId, CancellationToken cancellationToken);
}