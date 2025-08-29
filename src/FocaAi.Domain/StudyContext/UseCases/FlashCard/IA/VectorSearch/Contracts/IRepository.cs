using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.VectorSearch.Contracts;

public interface IRepository
{
    Task<Entities.FlashCard?> GetFlashCardWithEmbeddingAsync(Guid flashCardId, CancellationToken cancellationToken);
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken);
}