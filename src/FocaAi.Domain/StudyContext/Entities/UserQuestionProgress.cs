using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using System;

namespace FocaAi.Domain.StudyContext.Entities;

public class UserQuestionProgress : Entity
{
    // Construtor para EF Core
    protected UserQuestionProgress() { }

    public UserQuestionProgress(ExtendIdentityUser extendIdentityUser, Question question)
    {
        // Validações
        ArgumentNullException.ThrowIfNull(extendIdentityUser, nameof(extendIdentityUser));
        ArgumentNullException.ThrowIfNull(question, nameof(question));

        ExtendIdentityUser = extendIdentityUser;
        UserId = extendIdentityUser.Id; // Atribui o ID
        Question = question;
        QuestionId = question.Id; // Atribui o ID

        // Valores padrão do algoritmo SM-2
        EaseFactor = 2.5; 
        IntervalDays = 1;
        NextReviewDate = DateTime.UtcNow;
        CardStatus = CardStatus.NEW;
        LapsedCount = 0;
    }

    // --- Chaves Estrangeiras e Navegação ---
    public long UserId { get; private set; } // CHAVE ADICIONADA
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