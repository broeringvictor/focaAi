namespace FocaAi.Domain.StudyContext.Enums;

/// <summary>
///     Representa os diferentes estados de um cartão de estudo no sistema de repetição espaçada.
/// </summary>
public enum CardStatus
{
    /// <summary>
    ///     Cartão novo, ainda não foi estudado.
    /// </summary>
    NEW = 0,

    /// <summary>
    ///     Cartão em processo de aprendizado (ainda sendo memorizado).
    /// </summary>
    LEARNING = 1,

    /// <summary>
    ///     Cartão em revisão (já foi aprendido e está sendo revisado periodicamente).
    /// </summary>
    REVIEW = 2,

    /// <summary>
    ///     Cartão suspenso temporariamente pelo usuário.
    /// </summary>
    SUSPENDED = 3
}