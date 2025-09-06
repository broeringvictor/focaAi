using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Representa o estado de repetição espaçada (SM-2 adaptado). Imutável; atualizado via método Update(result).
/// </summary>
public sealed record Sm2Progress : ValueObject
{
    #region Constructors

    private Sm2Progress() { } // EF

    private Sm2Progress(
        double easeFactor,
        int intervalDays,
        DateTime nextReviewDate,
        CardStatus cardStatus,
        int lapsedCount)
    {
        EaseFactor = easeFactor;
        IntervalDays = intervalDays;
        NextReviewDate = nextReviewDate;
        CardStatus = cardStatus;
        LapsedCount = lapsedCount;
    }

    #endregion

    #region Factories

    /// <summary>Estado inicial padrão (SM-2 baseline).</summary>
    public static Sm2Progress CreateDefault(IDateTimeProvider? provider = null)
    {
        var nowDate = (provider?.UtcNow ?? DateTime.UtcNow).Date;
        return new Sm2Progress(
            easeFactor: 2.5,
            intervalDays: 1,
            nextReviewDate: nowDate,
            cardStatus: CardStatus.New,
            lapsedCount: 0);
    }

    #endregion

    #region Properties

    public double EaseFactor { get; }
    public int IntervalDays { get; }
    public DateTime NextReviewDate { get; }
    public CardStatus CardStatus { get; }
    public int LapsedCount { get; }

    #endregion

    #region Public Methods

    /// <summary>Aplica resultado de revisão retornando novo estado.</summary>
    public Sm2Progress Update(ReviewResult result)
        => new(
            result.NewEaseFactor,
            result.NewIntervalDays,
            result.NewNextReviewDate,
            result.NewCardStatus,
            result.NewLapsedCount);

    #endregion
}
