using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetAllFlashCard;

public record ResponseData(
    Guid Id,
    string? Title,
    LawSubject? SubjectsId
);