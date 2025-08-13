using FocaAi.Domain.SharedContext.ValueObjects;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;

public record Request(Guid Id, CreateFlashCardDto Data) : IRequest<Response>;
