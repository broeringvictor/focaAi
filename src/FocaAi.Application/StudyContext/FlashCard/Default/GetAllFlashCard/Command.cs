using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetAllFlashCard;

public record Command(
    LawSubject? SubjectsId,
    Guid userId,
    PaginedRequest PaginedRequest,
    string Sort = "createdDesc",
    bool IncludeStatement = false) : IRequest<PaginedResponse>;