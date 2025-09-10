using System;
using Xunit;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.Tests.SharedContext.Mocks;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class Sm2ProgressTest
{
    [Fact]
    public void ShouldCreateDefault_WithProvider_ShouldReturn_BaselineState()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 10, 9, 0, 0, DateTimeKind.Utc));
        var progress = Sm2Progress.CreateDefault(provider);

        Assert.Equal(2.5, progress.EaseFactor);
        Assert.Equal(1, progress.IntervalDays);
        Assert.Equal(provider.UtcNow.Date, progress.NextReviewDate.Date);
        Assert.Equal(CardStatus.New, progress.CardStatus);
        Assert.Equal(0, progress.LapsedCount);
    }

    [Fact]
    public void ShouldCreateDefault_WithoutProvider_ShouldReturn_BaselineState()
    {
        var progress = Sm2Progress.CreateDefault();

        Assert.Equal(2.5, progress.EaseFactor);
        Assert.Equal(1, progress.IntervalDays);
        Assert.Equal(CardStatus.New, progress.CardStatus);
        Assert.Equal(0, progress.LapsedCount);
        // NextReviewDate is set to DateTime.UtcNow.Date at creation time; ensure it's a Date value
        Assert.Equal(DateTime.UtcNow.Date, progress.NextReviewDate.Date);
    }

    [Fact]
    public void ShouldUpdate_ShouldReturn_NewInstance_WithAppliedReviewResult()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 11, 10, 0, 0, DateTimeKind.Utc));
        var original = Sm2Progress.CreateDefault(provider);

        var result = new ReviewResult(
            NewEaseFactor: 3.0,
            NewIntervalDays: 5,
            NewNextReviewDate: provider.UtcNow.Date.AddDays(5),
            NewCardStatus: CardStatus.Review,
            NewLapsedCount: 2);

        var updated = original.Update(result);

        // updated values come from result
        Assert.Equal(3.0, updated.EaseFactor);
        Assert.Equal(5, updated.IntervalDays);
        Assert.Equal(provider.UtcNow.Date.AddDays(5), updated.NextReviewDate.Date);
        Assert.Equal(CardStatus.Review, updated.CardStatus);
        Assert.Equal(2, updated.LapsedCount);

        // original remains unchanged (immutability)
        Assert.Equal(2.5, original.EaseFactor);
        Assert.Equal(1, original.IntervalDays);
        Assert.Equal(CardStatus.New, original.CardStatus);
        Assert.Equal(0, original.LapsedCount);
    }

    [Fact]
    public void ShouldUpdate_MultipleCalls_ShouldProduce_DifferentInstances()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 12, 11, 0, 0, DateTimeKind.Utc));
        var progress = Sm2Progress.CreateDefault(provider);

        var r1 = new ReviewResult(2.6, 3, provider.UtcNow.Date.AddDays(3), CardStatus.Review, 0);
        var p1 = progress.Update(r1);

        var r2 = new ReviewResult(2.7, 10, provider.UtcNow.Date.AddDays(10), CardStatus.Review, 0);
        var p2 = p1.Update(r2);

        Assert.NotSame(progress, p1);
        Assert.NotSame(p1, p2);

        Assert.Equal(2.6, p1.EaseFactor);
        Assert.Equal(3, p1.IntervalDays);

        Assert.Equal(2.7, p2.EaseFactor);
        Assert.Equal(10, p2.IntervalDays);
    }
}
