using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.CreateFlashCard;

public record ResponseData(Guid Id, Guid userId, string Statement, string? Title, LawSubject? SubjectsId);