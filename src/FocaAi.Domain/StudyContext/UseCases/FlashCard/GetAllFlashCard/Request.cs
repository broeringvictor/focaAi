using FocaAi.Domain.SharedContext.UseCases;
using FocaAi.Domain.SharedContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetAllFlashCard;

public record Request(Enums.LawSubject? SubjectsId, long userId, PaginedRequest PaginedRequest) : IRequest<PaginedResponse>;
