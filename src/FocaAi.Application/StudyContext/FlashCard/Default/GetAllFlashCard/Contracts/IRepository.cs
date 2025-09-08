using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetAllFlashCard.Contracts;

public interface IRepository : Domain.SharedContext.Repository.Abstractions.IRepository<Flashcard>
{
    Task<PaginedResponse> GetAllFlashCardsAsync(
        Guid userId,
        LawSubject? subjectsId, // opcional
        PaginedRequest paginedRequest,
        string sort,
        bool includeStatement,
        CancellationToken cancellationToken);
}