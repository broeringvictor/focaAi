using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.Deck.ReviewQuestion;

public sealed record ResponseData(
    Guid Id, long UserId, string Statement, string? Title, LawSubject? SubjectsId);