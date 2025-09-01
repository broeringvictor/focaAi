using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Application.StudyContext.FlashCard.IA.VectorSearch.Contracts;

public interface IRepository
{
    Task<Domain.StudyContext.Entities.FlashCard?> GetFlashCardWithEmbeddingAsync(Guid flashCardId, CancellationToken cancellationToken);
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken);
}