using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;

/// <summary>
///     Request para busca de questões similares.
/// </summary>
public record Request(VectorSearchDto Dto) : IRequest<Response>;