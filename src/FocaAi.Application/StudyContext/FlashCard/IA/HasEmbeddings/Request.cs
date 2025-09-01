using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.IA.HasEmbeddings;

public sealed record Request(Guid Id, Guid userId) : IRequest<Response>;