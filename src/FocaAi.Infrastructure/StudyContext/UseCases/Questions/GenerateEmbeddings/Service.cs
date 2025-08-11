using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Contracts;
using Microsoft.Extensions.Logging;
using Microsoft.ML.Tokenizers;
using OpenAI.Embeddings;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.GenerateEmbeddings;

/// <summary>
/// Service responsible for generating vector embeddings from text input.
/// </summary>
public sealed class Service(EmbeddingClient client, ILogger<Service> logger) : IService
{
    private static readonly Lazy<Tokenizer> _tokenizer =
        new(() => TiktokenTokenizer.CreateForModel("text-embedding-3-small"));

    private static readonly EmbeddingGenerationOptions _options = new() { Dimensions = 1536 };

    public async Task<float[]?> CreateEmbeddingAsync(string? input, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            logger.LogWarning("Input string is null or whitespace. Skipping embedding generation.");
            return null;
        }

        try
        {
            var tokenCount = _tokenizer.Value.CountTokens(input);
            logger.LogInformation("Generating embedding for input with {TokenCount} tokens.", tokenCount);

            var response = await client.GenerateEmbeddingAsync(input, _options, cancellationToken);

            if (response.Value is null)
            {
                logger.LogWarning("OpenAI client returned a null embedding value.");
                return null;
            }

            return response.Value.ToFloats().ToArray();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unexpected error occurred while generating the embedding.");
            return null;
        }
    }
}