using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard;

public record Request(UpdateFlashCardDto Data) : IRequest<Response>;
