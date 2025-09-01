using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.GetByIdFlashCard;

public sealed record ResponseData(
    Guid Id,
    Guid userId,
    string? Title,
    LawSubject? SubjectsId,
    List<Guid> QuestionIds,
    string Statement,
    List<string> ImageUrls,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    bool HasEmbedding,
    DateTime? EmbeddingCreatedAt
);