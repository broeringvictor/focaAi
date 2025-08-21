using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.WebApi.Contracts.Study;

/// <summary>
///     Payload recebido pela API para criação de FlashCard. O UserId é derivado do token JWT.
/// </summary>
public class CreateFlashcardInput
{
    [Required]
    [StringLength(10000, MinimumLength = 3)]
    public string Statement { get; set; } = null!;

    [StringLength(120)] public string? Title { get; set; }

    public LawSubject? SubjectsId { get; set; }
}