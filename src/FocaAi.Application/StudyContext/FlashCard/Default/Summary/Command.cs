using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.Summary;

public sealed record Command(Guid userId) : IRequest<Response>;