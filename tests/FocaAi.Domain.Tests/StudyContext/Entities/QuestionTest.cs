using System;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.StudyContext.Entities;
using FocaAi.Domain.StudyContext.Entities.Questions;
using FocaAi.Domain.StudyContext.Enums;
using Xunit;

namespace FocaAi.Domain.Tests.StudyContext.Entities;

public class QuestionTest
{
    private sealed class TestDateTimeProvider(DateTime now) : IDateTimeProvider { public DateTime UtcNow => now; }

    [Fact(DisplayName = "Should create valid Question with full data and Subject enum")]
    public void ShouldCreate_ValidQuestion_Succeeds()
    {
        var q = new Question(
            statement: "Enunciado da questão",
            alternativeA: "Alt A",
            alternativeB: "Alt B",
            alternativeC: "Alt C",
            alternativeD: "Alt D",
            correctAnswer: CorrectAlternative.A,
            subject: LawSubject.DIREITO_CIVIL);

        Assert.NotNull(q.Statement);
        Assert.Equal("Enunciado da questão", q.Statement.Value);
        Assert.Equal("Alt A", q.AlternativeA);
        Assert.Equal("Alt B", q.AlternativeB);
        Assert.Equal("Alt C", q.AlternativeC);
        Assert.Equal("Alt D", q.AlternativeD);
        Assert.Equal(CorrectAlternative.A, q.CorrectAnswer);
        Assert.Equal(LawSubject.DIREITO_CIVIL, q.SubjectsId);
    }

    [Fact(DisplayName = "Should throw when statement empty")]
    public void ShouldCreate_Invalid_EmptyStatement_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Question(
            statement: "   ",
            alternativeA: "A",
            alternativeB: "B",
            alternativeC: "C",
            alternativeD: "D",
            correctAnswer: CorrectAlternative.A));
    }

    [Fact(DisplayName = "Alternatives preserved exactly")]
    public void ShouldAlternatives_Preserved()
    {
        var q = new Question("Stmt", " A  ".Trim(), "B", "C", "D", CorrectAlternative.B);
        Assert.Equal("A", q.AlternativeA);
        Assert.Equal("B", q.AlternativeB);
        Assert.Equal("C", q.AlternativeC);
        Assert.Equal("D", q.AlternativeD);
    }

    [Fact(DisplayName = "Statement ValueObject immutability (new instance per re-create)")]
    public void ShouldStatement_Immutability_ViaReconstruction()
    {
        var q1 = new Question("Original", "A", "B", "C", "D", CorrectAlternative.C);
        var originalVo = q1.Statement;
        // Não existe método de update direto; imutabilidade validada pela ausência de mutação interna.
        Assert.Equal("Original", originalVo.Value);
        // Cria outra questão com mesmo texto -> VO diferente (normalização igual mas instância distinta)
        var q2 = new Question("Original", "A", "B", "C", "D", CorrectAlternative.C);
        Assert.Equal(q1.Statement.Value, q2.Statement.Value);
        Assert.NotSame(q1.Statement, q2.Statement);
    }

    [Fact(DisplayName = "Subject change via SetSubject overloads")]
    public void ShouldSubject_Change_Via_SetSubject()
    {
        var q = new Question("Stmt", "A", "B", "C", "D", CorrectAlternative.D, null);
        Assert.Null(q.SubjectsId);

        q.SetSubject(LawSubject.DIREITO_TRIBUTARIO);
        Assert.Equal(LawSubject.DIREITO_TRIBUTARIO, q.SubjectsId);

        q.SetSubject((LawSubject?)null);
        Assert.Null(q.SubjectsId);

        q.SetSubject("DIREITO_PENAL");
        Assert.Equal(LawSubject.DIREITO_PENAL, q.SubjectsId);

        var provider = new TestDateTimeProvider(DateTime.UtcNow.AddMinutes(5));
        var previousUpdate = q.Tracker.UpdatedAtUtc;
        q.SetSubject(LawSubject.DIREITO_CIVIL, provider);
        Assert.Equal(LawSubject.DIREITO_CIVIL, q.SubjectsId);
        Assert.True(q.Tracker.UpdatedAtUtc >= provider.UtcNow || q.Tracker.UpdatedAtUtc > previousUpdate);
    }

    [Fact(DisplayName = "Cannot create Question when any alternative empty")]
    public void ShouldCreate_Invalid_EmptyAlternative_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Question("Stmt", "", "B", "C", "D", CorrectAlternative.A));
        Assert.Throws<ArgumentException>(() => new Question("Stmt", "A", " ", "C", "D", CorrectAlternative.A));
    }
}
