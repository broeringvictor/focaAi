using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Application.StudyContext.FlashCard.Default.GetByIdFlashCard;

public sealed record ResponseData(
    Guid Id,
    Guid UserId,
    string? Title,
    LawSubject? SubjectsId,
    List<Guid> QuestionIds,
    string? Statement,
    List<string> ImageUrls,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    bool HasEmbedding,
    DateTime? EmbeddingCreatedAt
);