using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.Default.Summary;

public sealed record Request(Guid userId) : IRequest<Response>;