using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.UpdateFlashCard;

public record Request(UpdateFlashCardDto Data) : IRequest<Response>;
