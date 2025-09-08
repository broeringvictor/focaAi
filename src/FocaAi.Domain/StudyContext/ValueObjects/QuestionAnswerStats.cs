using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.ValueObjects;

/// <summary>
/// Estatísticas imutáveis de desempenho de um usuário em uma questão específica.
/// Não controla agendamento (isso fica no flashcard), apenas registros de acertos/erros.
/// </summary>
public sealed record QuestionAnswerStats : ValueObject
{
    #region Constructors

    private QuestionAnswerStats() { } // EF

    private QuestionAnswerStats(
        int totalAttempts,
        int correctAnswers,
        int incorrectAnswers,
        int currentStreak,
        int longestStreak,
        DateTime? lastAnswerAtUtc,
        bool? lastAnswerWasCorrect)
    {
        TotalAttempts = totalAttempts;
        CorrectAnswers = correctAnswers;
        IncorrectAnswers = incorrectAnswers;
        CurrentStreak = currentStreak;
        LongestStreak = longestStreak;
        LastAnswerAtUtc = lastAnswerAtUtc;
        LastAnswerWasCorrect = lastAnswerWasCorrect;
    }

    #endregion

    #region Factories

    public static QuestionAnswerStats CreateEmpty()
        => new(0, 0, 0, 0, 0, null, null);

    #endregion

    #region Properties

    public int TotalAttempts { get; }
    public int CorrectAnswers { get; }
    public int IncorrectAnswers { get; }
    public int CurrentStreak { get; }
    public int LongestStreak { get; }
    public DateTime? LastAnswerAtUtc { get; }
    public bool? LastAnswerWasCorrect { get; }

    #endregion

    #region Public Methods

    public QuestionAnswerStats RegisterAnswer(bool isCorrect, IDateTimeProvider provider)
    {
        var totalAttempts = TotalAttempts + 1;
        var correct = CorrectAnswers + (isCorrect ? 1 : 0);
        var incorrect = IncorrectAnswers + (isCorrect ? 0 : 1);
        var newCurrentStreak = isCorrect ? CurrentStreak + 1 : 0;
        var newLongestStreak = newCurrentStreak > LongestStreak ? newCurrentStreak : LongestStreak;
        var now = provider.UtcNow;

        return new QuestionAnswerStats(
            totalAttempts,
            correct,
            incorrect,
            newCurrentStreak,
            newLongestStreak,
            now,
            isCorrect);
    }

    #endregion
}

