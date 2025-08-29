using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard;

public sealed record Request(Guid Id, long UserId) : IRequest<Response>;