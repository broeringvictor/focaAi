using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard;

public class UpdateFlashCardDto
{
    [Required] public required Guid Id { get; set; }

    [Required]
    [StringLength(10000, MinimumLength = 3)]
    public required string Statement { get; set; }

    [StringLength(120)] public string? Title { get; set; }

    public LawSubject? SubjectsId { get; set; }
}