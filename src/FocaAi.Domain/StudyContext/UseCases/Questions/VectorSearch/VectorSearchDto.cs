using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.VectorSearch;

/// <summary>
/// DTO for vector search of similar questions.
/// </summary>
public class VectorSearchDto
{
    /// <summary>
    /// Question ID to find similar questions for.
    /// </summary>
    [Required(ErrorMessage = "O Id da pergunta é obrigatório.")]
    public Guid QuestionId { get; set; }
    
    /// <summary>
    /// Number of top similar questions to return.
    /// </summary>
    [Range(1, 100, ErrorMessage = "TopK deve estar entre 1 e 100.")]
    public int TopK { get; set; } = 5;
}