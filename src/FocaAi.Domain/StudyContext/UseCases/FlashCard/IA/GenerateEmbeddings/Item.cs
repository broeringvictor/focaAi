namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.GenerateEmbeddings;

/// <summary>
///     Represents the result of a single question embedding generation attempt.
/// </summary>
/// <param name="Id">The unique identifier of the question.</param>
/// <param name="Updated">A flag indicating if the embedding was successfully generated and set.</param>
public sealed record Item(Guid Id, bool Updated);