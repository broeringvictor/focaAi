using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.IA.HasEmbeddings;

public sealed record Command(Guid Id, Guid userId) : IRequest<Response>;