using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard;

public sealed record Request(Guid Id, Guid userId) : IRequest<Response>;