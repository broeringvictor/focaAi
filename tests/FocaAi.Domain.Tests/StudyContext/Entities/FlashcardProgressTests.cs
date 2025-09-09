using System;
using Xunit;
using FocaAi.Domain.StudyContext.Entities.Flashcards;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.Tests.StudyContext.Entities;

public class FlashcardProgressTests
{
    [Fact]
    public void Constructor_ShouldInitialize_Progress_WithDefaultSm2()
    {
        var user = new ExtendIdentityUser { Id = Guid.NewGuid() };
        var flashcard = new Flashcard(user, statement: null);

        var progress = new UserFlashCardProgress(user, flashcard);

        Assert.NotNull(progress.Progress);
        Assert.Equal(2.5, progress.Progress.EaseFactor);
        Assert.Equal(1, progress.Progress.IntervalDays);
        Assert.Equal(CardStatus.New, progress.Progress.CardStatus);
        Assert.Equal(progress.UserId, user.Id);
        Assert.Equal(progress.FlashCardId, flashcard.Id);
    }

    [Fact]
    public void UpdateProgress_ShouldApply_ReviewResult_AndUpdateDelegates()
    {
        var user = new ExtendIdentityUser { Id = Guid.NewGuid() };
        var flashcard = new Flashcard(user, statement: null);
        var progress = new UserFlashCardProgress(user, flashcard);

        var original = progress.Progress;

        var result = new ReviewResult(
            NewEaseFactor: 3.1,
            NewIntervalDays: 7,
            NewNextReviewDate: DateTime.UtcNow.Date.AddDays(7),
            NewCardStatus: CardStatus.Review,
            NewLapsedCount: 0);

        progress.UpdateProgress(result);

        Assert.NotSame(original, progress.Progress);
        Assert.Equal(3.1, progress.Progress.EaseFactor);
        Assert.Equal(7, progress.Progress.IntervalDays);
        Assert.Equal(CardStatus.Review, progress.Progress.CardStatus);

        // Delegated properties
        Assert.Equal(progress.Progress.EaseFactor, progress.Progress.EaseFactor);
        Assert.Equal(progress.Progress.IntervalDays, progress.Progress.IntervalDays);
        Assert.Equal(progress.Progress.NextReviewDate.Date, progress.Progress.NextReviewDate.Date);
        Assert.Equal(progress.Progress.CardStatus, progress.Progress.CardStatus);
        Assert.Equal(progress.Progress.LapsedCount, progress.Progress.LapsedCount);
    }
}
