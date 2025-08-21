using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.GenerateEmbeddings;

public class GenerateEmbeddingsDto
{
    /// <summary>
    ///     The maximum number of questions to process. Must be between 1 and 100.
    /// </summary>
    [Range(1, 100, ErrorMessage = "The value for Max must be between 1 and 100.")]
    public int Max { get; set; } = 10;
}