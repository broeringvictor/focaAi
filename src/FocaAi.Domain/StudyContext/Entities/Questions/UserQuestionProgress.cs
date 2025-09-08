using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.ValueObjects;
using FocaAi.Domain.SharedContext.Abstractions;

namespace FocaAi.Domain.StudyContext.Entities.Questions;

public class UserQuestionProgress
{
    // Construtor para EF Core
    protected UserQuestionProgress()
    {
        ExtendIdentityUser = null!;
        Question = null!;
        Stats = QuestionAnswerStats.CreateEmpty();
    }

    public UserQuestionProgress(ExtendIdentityUser extendIdentityUser, Question question) : base()
    {
        // Validações
        ArgumentNullException.ThrowIfNull(extendIdentityUser, nameof(extendIdentityUser));
        ArgumentNullException.ThrowIfNull(question, nameof(question));

        ExtendIdentityUser = extendIdentityUser;
        UserId = extendIdentityUser.Id;
        Question = question;
        QuestionId = question.Id;

        Stats = QuestionAnswerStats.CreateEmpty();
    }

    /// <summary>
    /// Estatísticas de respostas do usuário para esta questão.
    /// </summary>
    public QuestionAnswerStats Stats { get; private set; }

    /// <summary>
    /// Registra um acerto/erro durante o estudo do flashcard (questões agregadas).
    /// </summary>
    public void RegisterAnswer(bool isCorrect, IDateTimeProvider provider)
    {
        Stats = Stats.RegisterAnswer(isCorrect, provider);
    }

    // Exposed read-only convenience properties
    public int TotalAttempts => Stats.TotalAttempts;
    public int CorrectAnswers => Stats.CorrectAnswers;
    public int IncorrectAnswers => Stats.IncorrectAnswers;
    public int CurrentStreak => Stats.CurrentStreak;
    public int LongestStreak => Stats.LongestStreak;
    public DateTime? LastAnswerAtUtc => Stats.LastAnswerAtUtc;
    public bool? LastAnswerWasCorrect => Stats.LastAnswerWasCorrect;

    // --- Chaves Estrangeiras e Navegação ---
    public Guid UserId { get; private set; } 
    public ExtendIdentityUser ExtendIdentityUser { get; private set; }

    public Guid QuestionId { get; private set; }
    public Question Question { get; private set; }
}