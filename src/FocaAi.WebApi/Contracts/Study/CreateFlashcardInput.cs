using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.WebApi.Contracts.Study;

/// <summary>
///     Payload recebido pela API para criação de FlashCard. O UserId é derivado do token JWT.
/// </summary>
public class CreateFlashcardInput
{
    // Statement opcional
    [StringLength(10000, MinimumLength = 0)]
    public string? Statement { get; set; }

    [Required]
    [StringLength(120, MinimumLength = 3)]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "SubjectsId é obrigatório")]
    public LawSubject? SubjectsId { get; set; }
}