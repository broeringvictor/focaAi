using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.VectorSearch;

/// <summary>
///     DTO for vector search of similar questions.
/// </summary>
public class FlashcardVectorSearchDto
{
    /// <summary>
    /// ID do FlashCard para o qual se deseja encontrar questões similares.
    /// </summary>
    [Required(ErrorMessage = "O Id do FlashCard é obrigatório.")]
    public Guid? FlashCardId { get; set; }

    /// <summary>
    /// Número de questões similares a serem retornadas.
    /// </summary>
    [Range(1, 100, ErrorMessage = "TopK deve estar entre 1 e 100.")]
    public int TopK { get; set; } = 10;
}