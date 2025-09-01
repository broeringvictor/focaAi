using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.Deck.ReviewQuestion;

public sealed record ResponseData(
    Guid Id, Guid userId, string Statement, string? Title, LawSubject? SubjectsId);