using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.UpdateFlashCard;

public class UpdateFlashCardDto
{
    [Required]
    public required Guid Id { get; set; }

    [Required]
    [StringLength(10000, MinimumLength = 3)]
    public required string Statement { get; set; }

    [StringLength(120)]
    public string? Title { get; set; }

    public FocaAi.Domain.StudyContext.Enums.LawSubject? SubjectsId { get; set; }
}
