using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard;

public sealed record Request(Guid Id, Guid userId) : IRequest<Response>;