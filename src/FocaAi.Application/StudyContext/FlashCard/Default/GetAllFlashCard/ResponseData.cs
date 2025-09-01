using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetAllFlashCard;

public record ResponseData(
    Guid Id,
    string? Title,
    LawSubject? SubjectsId
);