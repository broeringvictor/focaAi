using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard;

public record Command(Guid userId, CreateFlashCardDto Data) : IRequest<Response>;