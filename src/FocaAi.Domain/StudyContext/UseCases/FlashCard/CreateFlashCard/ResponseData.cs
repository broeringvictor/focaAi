using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.CreateFlashCard;

public record ResponseData(Guid Id, Guid UserId, string Statement, string? Title, LawSubject? SubjectsId);