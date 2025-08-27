using FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings.Contracts;
using Microsoft.Extensions.Logging;
using Microsoft.ML.Tokenizers;
using OpenAI.Embeddings;
using System.Collections.Generic; // Necessário para List
using System.Linq; // Necessário para .Select e .ToList

namespace FocaAi.Infrastructure.StudyContext.UseCases.Questions.GenerateEmbeddings;

/// <summary>
///     Serviço responsável por gerar embeddings vetoriais a partir de textos.
///     Otimizado para suportar processamento em lote (batch).
/// </summary>
public sealed class Service(EmbeddingClient client, ILogger<Service> logger) : IService
{
    // --- MELHORIA: Mover para appsettings.json para fácil configuração ---
    // Você poderia injetar IOptions<OpenAiSettings> e ler estes valores de lá.
    private const string ModelName = "text-embedding-3-small";
    private const int ModelDimensions = 1536;
    
    // Lazy initialization é uma ótima prática para performance. Mantido.
    private static readonly Lazy<Tokenizer> _tokenizer =
        new(() => TiktokenTokenizer.CreateForModel(ModelName));

    private static readonly EmbeddingGenerationOptions _options = new() { Dimensions = ModelDimensions };

    /// <summary>
    ///     Gera o embedding para um único texto.
    ///     ⭐ OTIMIZAÇÃO: Este método agora chama a versão em lote para reutilizar a lógica.
    /// </summary>
    public async Task<float[]?> CreateEmbeddingAsync(string? input, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            logger.LogWarning("Input para embedding está nulo ou vazio.");
            return null;
        }

        var batchResult = await CreateEmbeddingsBatchAsync([input], cancellationToken);
        
        // Retorna o primeiro (e único) resultado da lista.
        return batchResult?.FirstOrDefault();
    }

    /// <summary>
    ///     ⚡ NOVO MÉTODO: Gera embeddings para uma lista de textos em uma única chamada de API.
    ///     Isso é muito mais rápido e eficiente do que chamadas individuais.
    /// </summary>
    /// <returns>
    ///     Uma lista de arrays de float. A lista terá o mesmo número de itens que a entrada.
    ///     Se um embedding específico falhar, sua posição na lista será nula.
    ///     Se a chamada inteira falhar, o método retornará null.
    /// </returns>
    public async Task<List<float[]?>?> CreateEmbeddingsBatchAsync(List<string> inputs, CancellationToken cancellationToken)
    {
        if (inputs is null || inputs.Count == 0)
        {
            logger.LogWarning("A lista de inputs para o lote de embeddings está nula ou vazia.");
            return []; // Retorna lista vazia para evitar erros no Handler
        }

        try
        {
            logger.LogInformation("Gerando embeddings para um lote de {BatchSize} itens.", inputs.Count);

            var response = await client.GenerateEmbeddingsAsync(inputs, _options, cancellationToken);
            
            if (response.Value is null)
            {
                logger.LogWarning("Cliente da OpenAI retornou um valor nulo para o lote de embeddings.");
                return null;
            }

            // Mapeia cada resultado de embedding para um array de float.
            // O OpenAI SDK garante que a ordem da saída é a mesma da entrada.
            var embeddings = response.Value
                .Select(embedding => embedding.ToFloats().ToArray())
                .ToList<float[]?>(); // Converte para List<float[]?>

            logger.LogInformation("Embeddings para o lote de {BatchSize} itens gerados com sucesso.", inputs.Count);
            return embeddings;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ocorreu um erro inesperado ao gerar o lote de embeddings.");
            return null; // A falha na chamada inteira retorna nulo
        }
    }
}