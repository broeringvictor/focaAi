namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Default.Summary;

public sealed record ResponseItem(int? SubjectsId, int Count, DateTime? LastModifiedUtc);