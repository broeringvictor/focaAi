namespace FocaAi.Application.StudyContext.FlashCard.IA.GenerateEmbeddings.Contracts;

public interface IRepository
{
    /// <summary>
    ///     Retorna todas as questões que NÁO possuem embedding vetorial persistida.
    /// </summary>
    public Task<Domain.StudyContext.Entities.Flashcard?> GetByIdAsync(Guid id, Guid userId,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}