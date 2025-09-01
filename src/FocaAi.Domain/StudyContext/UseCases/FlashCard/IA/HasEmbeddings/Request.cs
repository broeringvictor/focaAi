using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.HasEmbeddings;

public sealed record Request(Guid Id, Guid userId) : IRequest<Response>;