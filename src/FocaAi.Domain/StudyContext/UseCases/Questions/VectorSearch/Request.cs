using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;

/// <summary>
/// Request para busca de questões similares via embedding.
/// </summary>
/// <param name="QuestionId">Id da questão base para busca de similares.</param>
/// <param name="TopK">Quantidade de resultados desejados.</param>
public record Request(Guid QuestionId, int TopK = 5) : IRequest<Response>;