using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Entities.Questions;

namespace FocaAi.Application.StudyContext.FlashCard.IA.VectorSearch.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Flashcard>
{
    Task<Flashcard?> GetFlashCardWithEmbeddingAsync(Guid flashCardId, CancellationToken cancellationToken);
    Task<List<Question>> GetQuestionsWithEmbeddingsAsync(CancellationToken cancellationToken);
}