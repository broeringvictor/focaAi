using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.FlashCard.Default.CreateFlashCard;

public record ResponseData(Guid Id, Guid userId, string? Statement, string? Title, LawSubject? SubjectsId);
