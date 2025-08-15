using FocaAi.Domain.SharedContext.UseCases;
using FocaAi.Domain.StudyContext.Enums;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard.Contracts;

public interface IRepository {

    Task<PaginedResponse> GetAllFlashCardsAsync(
        long userId,
        LawSubject? subjectsId, // opcional
        PaginedRequest paginedRequest,
        CancellationToken cancellationToken);
}