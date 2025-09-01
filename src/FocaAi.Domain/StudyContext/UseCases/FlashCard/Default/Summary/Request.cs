using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.Summary;

public sealed record Request(Guid userId) : IRequest<Response>;