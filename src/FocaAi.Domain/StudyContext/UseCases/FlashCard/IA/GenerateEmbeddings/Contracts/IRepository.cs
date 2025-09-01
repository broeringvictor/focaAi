namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.GenerateEmbeddings.Contracts;

public interface IRepository
{
    /// <summary>
    ///     Retorna todas as questões que NÁO possuem embedding vetorial persistida.
    /// </summary>
    public Task<Entities.FlashCard?> GetByIdAsync(Guid id, Guid userId,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}