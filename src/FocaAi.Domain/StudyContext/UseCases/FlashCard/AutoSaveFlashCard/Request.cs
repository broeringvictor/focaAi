using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public record Request(AutoSaveFlashCardDto Data) : IRequest<Response>;