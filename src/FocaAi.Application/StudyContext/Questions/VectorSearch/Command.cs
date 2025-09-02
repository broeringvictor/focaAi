using MediatR;

namespace FocaAi.Application.StudyContext.Questions.VectorSearch;

/// <summary>
///     Command para busca de questões similares.
/// </summary>
public record Command(VectorSearchDto Dto) : IRequest<Response>;