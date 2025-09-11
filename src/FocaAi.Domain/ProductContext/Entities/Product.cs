using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.SharedContext.Abstractions; // added

namespace FocaAi.Domain.ProductContext.Entities;

/// <summary>
/// Entidade de Produto (Aggregate Root).
/// <para>Contém metadados (Description), Slug normalizado e Amount como Value Objects.</para>
/// <list type="bullet">
///   <item><description>Criar via fábricas Create(...).</description></item>
///   <item><description>Atualizações unitárias: UpdateDescription, UpdateSlug, UpdatePrice.</description></item>
///   <item><description>Edição completa combinada: Edit(...).</description></item>
///   <item><description>Ajustes de preço: IncreasePrice, DecreasePrice, ApplyPercentageDiscount.</description></item>
///   <item><description>Soft delete: Delete() (marca IsDeleted / DeletedAtUtc) e Restore().</description></item>
///   <item><description>Gets utilitários: GetTitle, GetSlugValue, GetPriceValue.</description></item>
///   <item><description>Guarda contra modificações após delete.</description></item>
/// </list>
/// </summary>
public sealed class Product : Entity, IAggregateRoot
{
    #region Constructors

    private Product() : base(Guid.CreateVersion7(), Tracker.Create())
    {
        // Para EF / Serializers
        Description = null!;
        Slug = null!;
        Amount = null!;
    }

    private Product(EntityDescription description, Slug slug, Amount amount)
        : base(Guid.CreateVersion7(), Tracker.Create())
    {
        Description = description;
        Slug = slug;
        Amount = amount;
    }

    #endregion

    #region Factories

    public static Product Create(EntityDescription description, Slug slug, Amount amount)
        => new(description, slug, amount);

    public static Product Create(
        string title,
        string? description,
        string? note,
        string slugRaw,
        decimal priceAmount)
        => new(
            EntityDescription.Create(title, description, note),
            Slug.Create(slugRaw),
            Amount.Create(priceAmount));

    #endregion

    #region Properties

    public EntityDescription Description { get; private set; }
    public Slug Slug { get; private set; }
    public Amount Amount { get; private set; }

    // (Soft delete removido aqui — usar Tracker.IsSoftDeleted())

    #endregion

    #region Public Methods

    // Renomeado de Update para Edit
    public void Edit(
        string title,
        string? description,
        string? note,
        string slugRaw,
        decimal priceAmount)
    {
        EnsureNotDeleted();
        UpdateDescription(title, description, note);
        UpdateSlug(slugRaw);
        UpdatePrice(priceAmount);
        TouchTracker();
    }

    // Mantido (opcional) para compatibilidade; delega para Edit
    public void Update(
        string title,
        string? description,
        string? note,
        string slugRaw,
        decimal priceAmount) => Edit(title, description, note, slugRaw, priceAmount);

    public void Delete()
    {
        if (Tracker.IsSoftDeleted()) return;
        Tracker.MarkDeleted(SystemProvider);
    }
    

    public void UpdateDescription(string title, string? description, string? note)
    {
        EnsureNotDeleted();
        Description = EntityDescription.Create(title, description, note);
        TouchTracker();
    }

    public void UpdateSlug(string slugRaw)
    {
        EnsureNotDeleted();
        Slug = Slug.Create(slugRaw);
        TouchTracker();
    }

    public void UpdatePrice(decimal amount)
    {
        EnsureNotDeleted();
        Amount = Amount.Create(amount);
        TouchTracker();
    }

    public void IncreasePrice(decimal delta)
    {
        EnsureNotDeleted();
        if (delta < 0) throw new ArgumentException("Delta não pode ser negativo", nameof(delta));
        Amount = Amount.Increase(delta);
        TouchTracker();
    }

    public void DecreasePrice(decimal delta)
    {
        EnsureNotDeleted();
        if (delta < 0) throw new ArgumentException("Delta não pode ser negativo", nameof(delta));
        Amount = Amount.Decrease(delta);
        TouchTracker();
    }

    public void ApplyPercentageDiscount(decimal percent)
    {
        EnsureNotDeleted();
        if (percent < 0) throw new ArgumentException("Percentual não pode ser negativo", nameof(percent));
        if (percent == 0) return;
        var discount = Amount.Percentage(percent);
        Amount = discount.Value >= Amount.Value
            ? Amount.Create(0m)
            : Amount.Decrease(discount.Value);
        TouchTracker();
    }

    #endregion

    #region Private Methods

    private void EnsureNotDeleted()
    {
        if (Tracker.IsSoftDeleted())
            throw new InvalidOperationException("Produto está deletado e não pode ser modificado");
    }

    private void TouchTracker() => Tracker.Update(SystemProvider);

    private static readonly IDateTimeProvider SystemProvider = new SystemDateTimeProvider();

    private sealed class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    #endregion
}