using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard;

public record Request(Guid userId, CreateFlashCardDto Data) : IRequest<Response>;