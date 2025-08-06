using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.StudyContext.Enums;
using System;

namespace FocaAi.Domain.StudyContext.Entities;

/// <summary>
/// Representa o progresso de um usuário em uma questão específica, 
/// utilizando algoritmo de repetição espaçada para otimizar o aprendizado.
/// </summary>
public class UserQuestionProgress : Entity
{
    /// <summary>
    /// Construtor protegido para uso do Entity Framework.
    /// </summary>
    protected UserQuestionProgress()
    {
        User = null!;
        Question = null!;
        EaseFactor = 2.5; // Valor padrão do algoritmo SM-2
        IntervalDays = 1;
        NextReviewDate = DateTime.UtcNow;
        CardStatus = CardStatus.NEW; // Assumindo que existe um enum CardStatus
        LapsedCount = 0;
    }

    /// <summary>
    /// Cria uma nova instância do progresso de uma questão para um usuário.
    /// </summary>
    /// <param name="user">O usuário que está estudando a questão.</param>
    /// <param name="question">A questão sendo estudada.</param>
    public UserQuestionProgress(User user, Question question)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user), "O usuário não pode ser nulo.");
        
        if (question == null)
            throw new ArgumentNullException(nameof(question), "A questão não pode ser nula.");

        User = user;
        Question = question;
        EaseFactor = 2.5; // Valor padrão do algoritmo SM-2
        IntervalDays = 1;
        NextReviewDate = DateTime.UtcNow;
        CardStatus = CardStatus.NEW;
        LapsedCount = 0;
    }

    /// <summary>
    /// Usuário associado ao progresso.
    /// </summary>
    public User User { get; private set; }
    
    public Question Question { get; private set; }

    /// <summary>
    /// Questão sendo estudada.
    /// </summary>

    /// <summary>
    /// Fator de facilidade usado no algoritmo de repetição espaçada (SM-2).
    /// Varia entre 1.3 e 2.5+, onde valores maiores indicam maior facilidade.
    /// </summary>
    public double EaseFactor { get; private set; }

    /// <summary>
    /// Intervalo em dias até a próxima revisão.
    /// </summary>
    public int IntervalDays { get; private set; }

    /// <summary>
    /// Data e hora da próxima revisão programada.
    /// </summary>
    public DateTime NextReviewDate { get; private set; }

    /// <summary>
    /// Status atual do cartão de estudo.
    /// </summary>
    public CardStatus CardStatus { get; private set; }

    /// <summary>
    /// Contador de vezes que o cartão foi esquecido/errado.
    /// </summary>
    public int LapsedCount { get; private set; }


    
}