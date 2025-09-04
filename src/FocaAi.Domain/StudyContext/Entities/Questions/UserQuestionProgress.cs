using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.StudyContext.Entities.Questions;

public class UserQuestionProgress
{
    // Construtor para EF Core
    protected UserQuestionProgress()
    {
        ExtendIdentityUser = null!;
        Question = null!;
    }

    public UserQuestionProgress(ExtendIdentityUser extendIdentityUser, Question question) : base()
    {
        // Validações
        ArgumentNullException.ThrowIfNull(extendIdentityUser, nameof(extendIdentityUser));
        ArgumentNullException.ThrowIfNull(question, nameof(question));

        ExtendIdentityUser = extendIdentityUser;
        userId = extendIdentityUser.Id; 
        Question = question;
        QuestionId = question.Id; 

        // Valores padrão do algoritmo SM-2
        EaseFactor = 2.5;
        IntervalDays = 1;
        NextReviewDate = DateTime.UtcNow;
        CardStatus = CardStatus.NEW;
        LapsedCount = 0;
    }
    /// <summary>
    /// Atualiza o estado de progresso com base no resultado de uma revisão.
    /// </summary>
    public void UpdateProgress(ReviewResult result)
    {
        EaseFactor = result.NewEaseFactor;
        IntervalDays = result.NewIntervalDays;
        NextReviewDate = result.NewNextReviewDate;
        CardStatus = result.NewCardStatus;
        LapsedCount = result.NewLapsedCount;
    }

    // --- Chaves Estrangeiras e Navegação ---
    public Guid userId { get; private set; } // CHAVE ADICIONADA
    public ExtendIdentityUser ExtendIdentityUser { get; private set; }

    public Guid QuestionId { get; private set; } // CHAVE ADICIONADA
    public Question Question { get; private set; }

    // --- Propriedades do Algoritmo de Repetição Espaçada ---
    public double EaseFactor { get; private set; }
    public int IntervalDays { get; private set; }
    public DateTime NextReviewDate { get; private set; }
    public CardStatus CardStatus { get; private set; }
    public int LapsedCount { get; private set; }
}