using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.IA.VectorSearch;

/// <summary>
///     DTO for vector search of similar questions.
/// </summary>
public class FlashcardVectorSearchDto
{
    /// <summary>
    ///     ID do FlashCard para o qual se deseja encontrar questões similares.
    /// </summary>
    [Required(ErrorMessage = "O Id do FlashCard é obrigatório.")]
    public required Guid FlashCardId { get; set; }

    /// <summary>
    ///     Número de questões similares a serem retornadas.
    /// </summary>
    [Range(1, 100, ErrorMessage = "TopK deve estar entre 1 e 100.")]
    public int Quantity { get; set; } = 10;
}