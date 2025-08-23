using System.ComponentModel.DataAnnotations;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.AutoSaveFlashCard;

public class AutoSaveFlashCardDto
{
    [Required] public required Guid Id { get; set; }

    [Required]
    [StringLength(10000, MinimumLength = 0)]
    public required string Statement { get; set; }

}