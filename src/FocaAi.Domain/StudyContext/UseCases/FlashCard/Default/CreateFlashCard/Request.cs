using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard;

public record Request(Guid userId, CreateFlashCardDto Data) : IRequest<Response>;