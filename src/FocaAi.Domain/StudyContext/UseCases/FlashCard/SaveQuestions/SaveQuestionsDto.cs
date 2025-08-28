using System.ComponentModel.DataAnnotations;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.SaveQuestions;

public class SaveQuestionsDto
{
    [MinLength(1, ErrorMessage = "Must have at least one question")]
    [MaxLength(10, ErrorMessage = "Must have at most 10 questions")]
    public required List<Guid> QuestionsId { get; set; }
    
    public required Guid FlashCardId { get; set; }
    
}