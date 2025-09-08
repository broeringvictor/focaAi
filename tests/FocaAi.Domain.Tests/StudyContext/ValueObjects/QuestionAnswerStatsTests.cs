using System;
using Xunit;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.Tests.SharedContext.Mocks;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class QuestionAnswerStatsTests
{
    [Fact]
    public void CreateEmpty_ShouldHaveZeroes_AndNulls()
    {
        var stats = QuestionAnswerStats.CreateEmpty();

        Assert.Equal(0, stats.TotalAttempts);
        Assert.Equal(0, stats.CorrectAnswers);
        Assert.Equal(0, stats.IncorrectAnswers);
        Assert.Equal(0, stats.CurrentStreak);
        Assert.Equal(0, stats.LongestStreak);
        Assert.Null(stats.LastAnswerAtUtc);
        Assert.Null(stats.LastAnswerWasCorrect);
    }

    [Fact]
    public void RegisterAnswer_Correct_ShouldIncrement_CorrectAndStreaks_AndSetLastAnswer()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 15, 12, 0, 0, DateTimeKind.Utc));
        var stats = QuestionAnswerStats.CreateEmpty();

        var updated = stats.RegisterAnswer(isCorrect: true, provider);

        Assert.Equal(1, updated.TotalAttempts);
        Assert.Equal(1, updated.CorrectAnswers);
        Assert.Equal(0, updated.IncorrectAnswers);
        Assert.Equal(1, updated.CurrentStreak);
        Assert.Equal(1, updated.LongestStreak);
        Assert.Equal(provider.UtcNow, updated.LastAnswerAtUtc);
        Assert.True(updated.LastAnswerWasCorrect);
    }

    [Fact]
    public void RegisterAnswer_Incorrect_ShouldIncrement_Incorrect_AndResetCurrentStreak()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 16, 13, 0, 0, DateTimeKind.Utc));
        var stats = QuestionAnswerStats.CreateEmpty();

        // first answer correct to build a streak
        var s1 = stats.RegisterAnswer(true, provider);
        // advance time
        provider.AdvanceTime(TimeSpan.FromMinutes(1));
        var s2 = s1.RegisterAnswer(false, provider);

        Assert.Equal(2, s2.TotalAttempts);
        Assert.Equal(1, s2.CorrectAnswers);
        Assert.Equal(1, s2.IncorrectAnswers);
        Assert.Equal(0, s2.CurrentStreak);
        Assert.Equal(1, s2.LongestStreak);
        Assert.False(s2.LastAnswerWasCorrect);
    }

    [Fact]
    public void RegisterAnswer_Multiple_ShouldUpdate_LongestStreakProperly()
    {
        var provider = new FakeDateTimeProvider(new DateTime(2025, 9, 17, 14, 0, 0, DateTimeKind.Utc));
        var stats = QuestionAnswerStats.CreateEmpty();

        var s1 = stats.RegisterAnswer(true, provider); // streak 1
        provider.AdvanceTime(TimeSpan.FromMinutes(1));
        var s2 = s1.RegisterAnswer(true, provider); // streak 2
        provider.AdvanceTime(TimeSpan.FromMinutes(1));
        var s3 = s2.RegisterAnswer(true, provider); // streak 3

        Assert.Equal(3, s3.TotalAttempts);
        Assert.Equal(3, s3.CorrectAnswers);
        Assert.Equal(0, s3.IncorrectAnswers);
        Assert.Equal(3, s3.CurrentStreak);
        Assert.Equal(3, s3.LongestStreak);
    }
}
