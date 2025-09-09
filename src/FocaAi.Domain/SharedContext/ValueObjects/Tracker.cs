using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.Exceptions;

namespace FocaAi.Domain.SharedContext.ValueObjects;

public sealed record Tracker : ValueObject
{
    #region Constructors

    private Tracker()
    {
    }

    private Tracker(DateTime createdAtUtc, DateTime cpdatedAtUtc)
    {
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = cpdatedAtUtc;
    }

    #endregion

    #region Factories

    public static Tracker Create()
        => new(DateTime.UtcNow, DateTime.UtcNow);

    public static Tracker Create(IDateTimeProvider dateTimeProvider)
        => new(dateTimeProvider.UtcNow, dateTimeProvider.UtcNow);

    #endregion

    #region Properties

    public DateTime CreatedAtUtc { get; }
    public DateTime UpdatedAtUtc { get; private set; }

    // Soft delete
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }

    #endregion

    #region Public Methods

    public void Update(IDateTimeProvider dateTimeProvider)
    {
        if (dateTimeProvider.UtcNow < CreatedAtUtc)
            throw new InvalidDateTimeProviderIsExpired("");

        UpdatedAtUtc = dateTimeProvider.UtcNow;
    }

    /// <summary>
    /// Marca como deletado (soft delete) se ainda não estiver. Atualiza UpdatedAtUtc.
    /// </summary>
    public void MarkDeleted(IDateTimeProvider dateTimeProvider)
    {
        if (IsDeleted) return;
        if (dateTimeProvider.UtcNow < CreatedAtUtc)
            throw new InvalidDateTimeProviderIsExpired("");

        IsDeleted = true;
        DeletedAtUtc = dateTimeProvider.UtcNow;
        UpdatedAtUtc = dateTimeProvider.UtcNow;
    }

    /// <summary>
    /// Retorna true se o tracker já foi marcado como deletado.
    /// </summary>
    public bool IsSoftDeleted() => IsDeleted;

    #endregion
}