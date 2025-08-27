using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings.Contracts;

public interface IRepository
{
    /// <summary>
    ///     Retorna todas as questões que NÁO possuem embedding vetorial persistida.
    /// </summary>
    public Task<FocaAi.Domain.StudyContext.Entities.FlashCard?> GetByIdAsync(Guid id, long userId,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}