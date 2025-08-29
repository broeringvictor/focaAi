using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetAllFlashCard.Contracts;

public interface IRepository
{
    Task<PaginedResponse> GetAllFlashCardsAsync(
        long userId,
        LawSubject? subjectsId, // opcional
        PaginedRequest paginedRequest,
        string sort,
        bool includeStatement,
        CancellationToken cancellationToken);
}