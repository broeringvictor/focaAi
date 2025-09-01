namespace FocaAi.Application.StudyContext.FlashCard.AutoSaveFlashCard.Contracts;

/// <summary>
///     Define o contrato de persistência de dados para o caso de uso de FlashCard.
/// </summary>
public interface IRepository
{
    /// <summary>
    ///     Busca um FlashCard pelo seu ID, garantindo que ele pertença ao usuário especificado. 🔑
    /// </summary>
    /// <param name="id">O ID do FlashCard a ser procurado.</param>
    /// <param name="ownerId">O ID do usuário proprietário do FlashCard.</param>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>
    ///     A entidade FlashCard se encontrada e pertencente ao usuário; caso contrário, retorna null.
    /// </returns>
    Task<Domain.StudyContext.Entities.FlashCard?> GetByIdAndOwnerAsync(Guid id, Guid? ownerId, CancellationToken cancellationToken);

    /// <summary>
    ///     Persiste todas as alterações rastreadas na base de dados (Padrão Unit of Work).
    /// </summary>
    /// <param name="cancellationToken">O token para cancelamento da operação.</param>
    /// <returns>Uma tarefa que representa a operação de salvamento assíncrona.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}