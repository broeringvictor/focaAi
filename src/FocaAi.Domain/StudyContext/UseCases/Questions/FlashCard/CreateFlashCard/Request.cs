using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard;

public record Request(CreateFlashCardDto Data) : IRequest<Response>;
