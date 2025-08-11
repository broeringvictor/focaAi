using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.Questions.FlashCard.CreateFlashCard;

/// <summary>
/// DTO para criação de um FlashCard baseado em markdown.
/// </summary>
public class CreateFlashCardDto
{
    /// <summary>
    /// Id do usuário proprietário do FlashCard.
    /// </summary>
    [Required]
    public required Guid UserId { get; set; }

    /// <summary>
    /// Conteúdo do enunciado/pergunta do FlashCard em Markdown.
    /// </summary>
    [Required(ErrorMessage = "O campo Statement (markdown) é obrigatório.")]
    [StringLength(10000, MinimumLength = 3, ErrorMessage = "O statement deve ter entre 3 e 10000 caracteres.")]
    public required string Statement { get; set; }

    /// <summary>
    /// Título curto opcional.
    /// </summary>
    [StringLength(120, ErrorMessage = "O título deve ter até 120 caracteres.")]
    public string? Title { get; set; }

    /// <summary>
    /// SubjectsId opcional (área do Direito) associada ao FlashCard.
    /// </summary>
    public Guid? SubjectsId { get; set; }
}
