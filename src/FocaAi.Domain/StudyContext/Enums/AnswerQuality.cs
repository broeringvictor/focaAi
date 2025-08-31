namespace FocaAi.Domain.StudyContext.Enums;

/// <summary>
/// Representa a qualidade da resposta do usuário, mapeada para os valores da fórmula SM-2.
/// </summary>
public enum AnswerQuality
{
    /// <summary>
    /// Errou completamente. Reseta o progresso. (q=0 na fórmula SM-2)
    /// </summary>
    Again = 0,
    
    /// <summary>
    /// Acertou com dificuldade. (q=3 na fórmula SM-2)
    /// </summary>
    Hard = 3,

    /// <summary>
    /// Acertou com confiança. (q=4 na fórmula SM-2)
    /// </summary>
    Good = 4,

    /// <summary>
    /// Acertou com muita facilidade. (q=5 na fórmula SM-2)
    /// </summary>
    Easy = 5
}