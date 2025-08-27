using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch;

/// <summary>
///     Request para busca de questões similares.
/// </summary>
public record Request(FlashcardVectorSearchDto Dto) : IRequest<Response>;