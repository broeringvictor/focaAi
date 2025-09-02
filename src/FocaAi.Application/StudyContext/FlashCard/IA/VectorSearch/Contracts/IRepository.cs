using FocaAi.Domain.StudyContext.Entities;

namespace FocaAi.Application.StudyContext.FlashCard.IA.VectorSearch.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Domain.StudyContext.Entities.Flashcard>
{
    Task<Domain.StudyContext.Entities.Flashcard?> GetFlashCardWithEmbeddingAsync(Guid flashCardId, CancellationToken cancellationToken);
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken);
}