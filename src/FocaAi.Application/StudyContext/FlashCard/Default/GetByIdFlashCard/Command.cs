using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard;

public sealed record Command(Guid Id, Guid UserId) : IRequest<Response>;