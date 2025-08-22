using System;
namespace FocaAi.Domain.StudyContext.UseCases.FlashCard.Summary;

public sealed record ResponseItem(int? SubjectsId, int Count, DateTime? LastModifiedUtc);
