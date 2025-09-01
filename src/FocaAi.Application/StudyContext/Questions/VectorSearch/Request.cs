using MediatR;

namespace FocaAi.Application.StudyContext.Questions.VectorSearch;

/// <summary>
///     Request para busca de questões similares.
/// </summary>
public record Request(VectorSearchDto Dto) : IRequest<Response>;