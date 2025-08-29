using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetAllFlashCard;

public record Request(
    LawSubject? SubjectsId,
    long userId,
    PaginedRequest PaginedRequest,
    string Sort = "createdDesc",
    bool IncludeStatement = false) : IRequest<PaginedResponse>;