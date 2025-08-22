using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;

public sealed record Request(long UserId) : IRequest<Response>;

