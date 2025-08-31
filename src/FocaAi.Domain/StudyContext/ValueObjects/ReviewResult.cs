using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Contém o resultado do cálculo do algoritmo de repetição espaçada.
/// </summary>
public record ReviewResult(
    double NewEaseFactor,
    int NewIntervalDays,
    DateTime NewNextReviewDate,
    CardStatus NewCardStatus,
    int NewLapsedCount);