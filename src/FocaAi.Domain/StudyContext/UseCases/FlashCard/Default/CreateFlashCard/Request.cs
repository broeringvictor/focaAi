using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard;

public record Request(long UserId, CreateFlashCardDto Data) : IRequest<Response>;