using FocaAi.Domain.SharedContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;

public record Request(long UserId, CreateFlashCardDto Data) : IRequest<Response>;
