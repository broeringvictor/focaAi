using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.IA.VectorSearch;

/// <summary>
///     Command para busca de questões similares.
/// </summary>
public record Request(FlashcardVectorSearchDto Dto) : IRequest<Response>;