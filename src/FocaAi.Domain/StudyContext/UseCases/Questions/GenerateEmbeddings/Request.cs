using MediatR;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;

/// <summary>
///     Represents the request to generate embeddings for questions, specifying the maximum number to process.
/// </summary>
/// <param name="Max">The maximum number of questions to process.</param>
public record Request(int Max) : IRequest<Response>;