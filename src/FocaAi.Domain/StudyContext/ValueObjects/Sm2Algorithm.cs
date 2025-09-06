using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.SharedContext.Abstractions;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Implementa um algoritmo de repetição espaçada inspirado no SM-2/Anki, operando sobre Sm2Progress.
/// </summary>
public static class Sm2Algorithm
{
    private const double MinEaseFactor = 1.3;
    private const double EaseFactorPenaltyOnLapse = 0.20;
    private const double EaseFactorPenaltyOnHard = 0.15;
    private const int LearningIntervalDays = 1;
    private const int FirstReviewIntervalDays = 3;

    /// <summary>
    /// Calcula as novas informações de revisão para um progresso com base na qualidade da resposta.
    /// </summary>
    public static ReviewResult CalculateNextReview(
        Sm2Progress currentProgress,
        AnswerQuality quality,
        IDateTimeProvider? provider = null)
    {
        if (quality == AnswerQuality.Again)
            return HandleLapse(currentProgress, provider);

        if (currentProgress.CardStatus is CardStatus.New or CardStatus.Learning)
            return HandleLearning(currentProgress, quality, provider);

        return HandleReview(currentProgress, quality, provider);
    }

    /// <summary>
    /// Conveniência: aplica o resultado e retorna novo Sm2Progress.
    /// </summary>
    public static Sm2Progress ApplyAndUpdate(
        Sm2Progress currentProgress,
        AnswerQuality quality,
        IDateTimeProvider? provider = null)
    {
        var result = CalculateNextReview(currentProgress, quality, provider);
        return currentProgress.Update(result);
    }

    private static ReviewResult HandleReview(
        Sm2Progress currentProgress,
        AnswerQuality quality,
        IDateTimeProvider? provider)
    {
        double newEaseFactor;
        int newInterval;

        switch (quality)
        {
            case AnswerQuality.Hard:
                newEaseFactor = Math.Max(MinEaseFactor, currentProgress.EaseFactor - EaseFactorPenaltyOnHard);
                newInterval = (int)Math.Round(currentProgress.IntervalDays * 1.2);
                break;
            case AnswerQuality.Easy:
                newEaseFactor = CalculateNewEaseFactor(currentProgress.EaseFactor, quality);
                newInterval = (int)Math.Round(currentProgress.IntervalDays * newEaseFactor * 1.3);
                break;
            default: // Good
                newEaseFactor = CalculateNewEaseFactor(currentProgress.EaseFactor, quality);
                newInterval = (int)Math.Round(currentProgress.IntervalDays * newEaseFactor);
                break;
        }

        newInterval = Math.Max(newInterval, currentProgress.IntervalDays + 1);
        var today = (provider?.UtcNow ?? DateTime.UtcNow).Date;
        var nextReviewDate = today.AddDays(newInterval);

        return new ReviewResult(newEaseFactor, newInterval, nextReviewDate, CardStatus.Review, currentProgress.LapsedCount);
    }

    private static ReviewResult HandleLearning(
        Sm2Progress currentProgress,
        AnswerQuality quality,
        IDateTimeProvider? provider)
    {
        var today = (provider?.UtcNow ?? DateTime.UtcNow).Date;

        if (quality == AnswerQuality.Hard)
        {
            var nextDate = today.AddDays(LearningIntervalDays);
            return new ReviewResult(currentProgress.EaseFactor, LearningIntervalDays, nextDate, CardStatus.Learning, currentProgress.LapsedCount);
        }

        var graduationDate = today.AddDays(FirstReviewIntervalDays);
        double newEaseFactor = CalculateNewEaseFactor(currentProgress.EaseFactor, quality);
        return new ReviewResult(newEaseFactor, FirstReviewIntervalDays, graduationDate, CardStatus.Review, currentProgress.LapsedCount);
    }

    private static ReviewResult HandleLapse(
        Sm2Progress currentProgress,
        IDateTimeProvider? provider)
    {
        double newEaseFactor = Math.Max(MinEaseFactor, currentProgress.EaseFactor - EaseFactorPenaltyOnLapse);
        int newLapsedCount = currentProgress.LapsedCount + 1;

        var today = (provider?.UtcNow ?? DateTime.UtcNow).Date;
        var nextReviewDate = today.AddDays(LearningIntervalDays);

        return new ReviewResult(newEaseFactor, LearningIntervalDays, nextReviewDate, CardStatus.Learning, newLapsedCount);
    }

    private static double CalculateNewEaseFactor(double oldEaseFactor, AnswerQuality quality)
    {
        double q = (int)quality;
        double updated = oldEaseFactor + (0.1 - (5 - q) * (0.08 + (5 - q) * 0.02));
        return Math.Max(MinEaseFactor, updated);
    }
}