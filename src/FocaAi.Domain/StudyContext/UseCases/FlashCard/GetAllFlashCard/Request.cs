using FocaAi.Domain.SharedContext.UseCases;
using FocaAi.Domain.SharedContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;

public record Request(Enums.LawSubject? SubjectsId, Guid UserId, PaginedRequest PaginedRequest) : IRequest<PaginedResponse>;
