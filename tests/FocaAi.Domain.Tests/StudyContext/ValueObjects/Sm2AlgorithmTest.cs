using System;
using Xunit;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.Tests.SharedContext.Mocks;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class Sm2AlgorithmTest
{
    [Fact]
    public void ShouldLearning_Hard_ShouldSchedule_LearningInterval()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 1, 2, 0, 0, DateTimeKind.Utc));
        var progress = Sm2Progress.CreateDefault(provider);

        var result = Sm2Algorithm.CalculateNextReview(progress, AnswerQuality.Hard, provider);

        Assert.Equal(1, result.NewIntervalDays);
        Assert.Equal(CardStatus.Learning, result.NewCardStatus);
        Assert.Equal(progress.LapsedCount, result.NewLapsedCount);
        Assert.Equal(progress.EaseFactor, result.NewEaseFactor);
        Assert.Equal(provider.UtcNow.Date.AddDays(1), result.NewNextReviewDate.Date);
    }

    [Fact]
    public void ShouldLearning_Good_ShouldGraduate_ToReview_WithFirstInterval()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 2, 3, 0, 0, DateTimeKind.Utc));
        var progress = Sm2Progress.CreateDefault(provider);

        var result = Sm2Algorithm.CalculateNextReview(progress, AnswerQuality.Good, provider);

        Assert.Equal(3, result.NewIntervalDays);
        Assert.Equal(CardStatus.Review, result.NewCardStatus);
        // baseline ease factor (2.5) stays the same for Good on baseline
        Assert.Equal(2.5, result.NewEaseFactor);
        Assert.Equal(provider.UtcNow.Date.AddDays(3), result.NewNextReviewDate.Date);
    }

    [Fact]
    public void ShouldReview_Hard_ShouldDecrease_EaseFactor_AndIncreaseInterval()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 3, 4, 0, 0, DateTimeKind.Utc));
        var initial = Sm2Progress.CreateDefault(provider);
        // Graduate to review first
        var graduated = Sm2Algorithm.ApplyAndUpdate(initial, AnswerQuality.Good, provider);
        Assert.Equal(CardStatus.Review, graduated.CardStatus);

        var result = Sm2Algorithm.CalculateNextReview(graduated, AnswerQuality.Hard, provider);

        var expectedEase = Math.Max(1.3, graduated.EaseFactor - 0.15);
        var expectedInterval = (int)Math.Round(graduated.IntervalDays * 1.2);
        expectedInterval = Math.Max(expectedInterval, graduated.IntervalDays + 1);

        Assert.Equal(expectedEase, result.NewEaseFactor);
        Assert.Equal(expectedInterval, result.NewIntervalDays);
        Assert.Equal(provider.UtcNow.Date.AddDays(expectedInterval), result.NewNextReviewDate.Date);
        Assert.Equal(CardStatus.Review, result.NewCardStatus);
    }

    [Fact]
    public void ShouldReview_Easy_ShouldIncrease_EaseFactor_AndGrowIntervalSignificantly()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 4, 5, 0, 0, DateTimeKind.Utc));
        var initial = Sm2Progress.CreateDefault(provider);
        var graduated = Sm2Algorithm.ApplyAndUpdate(initial, AnswerQuality.Good, provider);

        var result = Sm2Algorithm.CalculateNextReview(graduated, AnswerQuality.Easy, provider);

        // calculate expected ease factor using same formula as algorithm
        double q = (int)AnswerQuality.Easy;
        double expectedEase = graduated.EaseFactor + (0.1 - (5 - q) * (0.08 + (5 - q) * 0.02));
        expectedEase = Math.Max(1.3, expectedEase);

        var expectedInterval = (int)Math.Round(graduated.IntervalDays * expectedEase * 1.3);
        expectedInterval = Math.Max(expectedInterval, graduated.IntervalDays + 1);

        Assert.Equal(expectedEase, result.NewEaseFactor);
        Assert.Equal(expectedInterval, result.NewIntervalDays);
        Assert.Equal(provider.UtcNow.Date.AddDays(expectedInterval), result.NewNextReviewDate.Date);
        Assert.Equal(CardStatus.Review, result.NewCardStatus);
    }

    [Fact]
    public void ShouldLapse_Again_Should_SetLearning_AndIncreaseLapsedCount_AndDecreaseEaseFactor_ButNotBelowMin()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 5, 6, 0, 0, DateTimeKind.Utc));
        var progress = Sm2Progress.CreateDefault(provider);

        var result = Sm2Algorithm.CalculateNextReview(progress, AnswerQuality.Again, provider);

        Assert.Equal(CardStatus.Learning, result.NewCardStatus);
        Assert.Equal(1, result.NewIntervalDays);
        Assert.Equal(progress.LapsedCount + 1, result.NewLapsedCount);
        var expectedEf = Math.Max(1.3, progress.EaseFactor - 0.20);
        Assert.Equal(expectedEf, result.NewEaseFactor);
        Assert.Equal(provider.UtcNow.Date.AddDays(1), result.NewNextReviewDate.Date);
    }

    [Fact]
    public void ShouldEaseFactor_ShouldNotDrop_Below_Minimum_OnReview_Hard()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 6, 7, 0, 0, DateTimeKind.Utc));
        var baseline = Sm2Progress.CreateDefault(provider);
        // create a progress with low ease factor
        var lowEfProgress = baseline.Update(new ReviewResult(1.35, 10, provider.UtcNow.Date, CardStatus.Review, 0));

        var result = Sm2Algorithm.CalculateNextReview(lowEfProgress, AnswerQuality.Hard, provider);

        Assert.Equal(1.3, result.NewEaseFactor);
    }

    [Fact]
    public void ShouldApplyAndUpdate_ShouldReturn_NewSm2Progress_WithAppliedValues()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 7, 8, 0, 0, DateTimeKind.Utc));
        var progress = Sm2Progress.CreateDefault(provider);

        var updated = Sm2Algorithm.ApplyAndUpdate(progress, AnswerQuality.Good, provider);

        Assert.NotSame(progress, updated);
        Assert.Equal(CardStatus.Review, updated.CardStatus);
        Assert.Equal(3, updated.IntervalDays);
        Assert.Equal(provider.UtcNow.Date.AddDays(3), updated.NextReviewDate.Date);
    }
}
