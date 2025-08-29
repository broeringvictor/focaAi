using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.Summary;

public sealed record Request(long UserId) : IRequest<Response>;