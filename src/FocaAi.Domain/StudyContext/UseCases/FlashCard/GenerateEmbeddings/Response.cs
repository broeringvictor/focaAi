namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.GenerateEmbeddings;

/// <summary>
///     Represents the result of a single question embedding generation attempt.
/// </summary>
/// <param name="Id">The unique identifier of the question.</param>
/// <param name="Updated">A flag indicating if the embedding was successfully generated and set.</param>
public sealed record Item(Guid Id, bool Updated);

/// <summary>
///     Represents the response for the generate embeddings use case.
/// </summary>
public class Response : SharedContext.UseCases.Response
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Response" /> class for a failed or empty operation.
    /// </summary>
    /// <param name="message">The message describing the result.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    public Response(string message, int statusCode) : base(message, statusCode)
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="Response" /> class for a successful operation.
    /// </summary>
    /// <param name="processed">The total number of questions processed.</param>
    /// <param name="updated">The number of questions successfully updated with an embedding.</param>
    /// <param name="items">A list detailing the outcome for each processed question.</param>
    /// <param name="message">An optional message describing the result.</param>
// Corrected Constructor
    public Response(int processed, int updated, List<Item> items, string? message = null)
    {
        Processed = processed;
        Updated = updated;
        Items = items;
        Message = message ?? string.Empty;
        StatusCode = 200;
    }

    /// <summary>
    ///     Gets the total number of questions that were processed.
    /// </summary>
    public int Processed { get; set; }

    /// <summary>
    ///     Gets the number of questions that were successfully updated.
    /// </summary>
    public int Updated { get; set; }

    /// <summary>
    ///     Gets the list of processed items and their update status.
    /// </summary>
    public List<Item> Items { get; set; } = new();
}