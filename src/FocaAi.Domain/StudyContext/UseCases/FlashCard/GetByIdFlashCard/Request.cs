using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GetByIdFlashCard;

public sealed record Request(Guid Id, long UserId) : IRequest<Response>;
