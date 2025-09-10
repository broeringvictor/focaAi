using System;
using Xunit;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.StudyContext.Enums;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class AlternativeQuestionsTest
{
    [Fact]
    public void ShouldCreate_ShouldNormalize_AndStoreValues()
    {
        var vo = AlternativeQuestions.Create(
            "  Texto   A  ",
            "Texto   B",
            "Texto C ",
            "  Texto   D ",
            CorrectAlternative.C);

        Assert.Equal("Texto A", vo.A);
        Assert.Equal("Texto B", vo.B);
        Assert.Equal("Texto C", vo.C);
        Assert.Equal("Texto D", vo.D);
        Assert.Equal(CorrectAlternative.C, vo.CorrectAnswer);
    }

    [Theory]
    [InlineData("", "B", "C", "D", "a")]
    [InlineData("A", " ", "C", "D", "b")]
    [InlineData("A", "B", "\t", "D", "c")]
    [InlineData("A", "B", "C", "\n", "d")]
    public void ShouldCreate_ShouldThrow_WhenAnyAlternativeEmpty(
        string a, string b, string c, string d, string correctLetter)
    {
        var correct = Enum.Parse<CorrectAlternative>(correctLetter.ToUpperInvariant());
        Assert.Throws<ArgumentException>(() =>
            AlternativeQuestions.Create(a, b, c, d, correct));
    }

    [Fact]
    public void ShouldIsCorrect_ShouldMatch_ByEnum()
    {
        var vo = AlternativeQuestions.Create("A1", "B1", "C1", "D1", CorrectAlternative.D);
        Assert.True(vo.IsCorrect(CorrectAlternative.D));
        Assert.False(vo.IsCorrect(CorrectAlternative.A));
    }

    [Theory]
    [InlineData("a", CorrectAlternative.A)]
    [InlineData("B", CorrectAlternative.B)]
    [InlineData(" c ", CorrectAlternative.C)]
    [InlineData("D", CorrectAlternative.D)]
    public void ShouldIsCorrect_ShouldMatch_ByLetter(string answer, CorrectAlternative correct)
    {
        var vo = AlternativeQuestions.Create("Aa", "Bb", "Cc", "Dd", correct);
        Assert.True(vo.IsCorrect(answer));
    }

    [Theory]
    [InlineData("X")]
    [InlineData("Z")]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldIsCorrect_ShouldReturnFalse_ForInvalidLetters(string answer)
    {
        var vo = AlternativeQuestions.Create("A", "B", "C", "D", CorrectAlternative.B);
        Assert.False(vo.IsCorrect(answer));
    }

    [Fact]
    public void ShouldUpdate_ShouldReturn_NewInstance_WithNewValues()
    {
        var original = AlternativeQuestions.Create("A", "B", "C", "D", CorrectAlternative.A);
        var updated = original.Update(" A2  ", "B2", " C2 ", " D2  ", CorrectAlternative.C);

        Assert.NotSame(original, updated);
        Assert.Equal("A2", updated.A);
        Assert.Equal("B2", updated.B);
        Assert.Equal("C2", updated.C);
        Assert.Equal("D2", updated.D);
        Assert.Equal(CorrectAlternative.C, updated.CorrectAnswer);

        // original imutável
        Assert.Equal("A", original.A);
        Assert.Equal(CorrectAlternative.A, original.CorrectAnswer);
    }
}
