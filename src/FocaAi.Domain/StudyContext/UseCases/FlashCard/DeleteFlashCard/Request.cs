using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.DeleteFlashCard;

public record Request(long Id) : IRequest<Response>;
