using MediatR;

namespace FocaAi.Application.StudyContext.FlashCard.IA.VectorSearch;

/// <summary>
///     Command para busca de questões similares.
/// </summary>
public record Command(FlashcardVectorSearchDto Dto) : IRequest<Response>;