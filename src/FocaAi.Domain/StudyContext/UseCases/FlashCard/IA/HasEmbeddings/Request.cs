using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.HasEmbeddings;

public sealed record Request(Guid Id, long UserId) : IRequest<Response>;