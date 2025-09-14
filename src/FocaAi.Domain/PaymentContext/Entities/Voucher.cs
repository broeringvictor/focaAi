using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.SharedContext.Aggregates.Abstractions;

namespace FocaAi.Domain.PaymentContext.Entities;

public class Voucher : Entity, IAggregateRoot
{
    #region Constructors
    
    private Voucher() : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        // EF / Serialization
        VoucherCode = null!;
        Description = null!;
        DiscountValidity = null!;
        CreatedByEmail = null!;
    }

    private Voucher(VoucherCode code, EntityDescription description, DiscountValidity validity, string createdByEmail, IDateTimeProvider provider)
        : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create(provider))
    {
        VoucherCode = code;
        Description = description;
        DiscountValidity = validity;
        CreatedByEmail = NormalizeEmail(createdByEmail);
    }
    
    #endregion

    #region Factories

    public static Voucher Create(
        string codeRaw,
        decimal amount,
        string title,
        string? description,
        string? note,
        DateTime startDateUtc,
        DateTime endDateUtc,
        string createdByEmail,
        IDateTimeProvider? provider = null)
    {
        var p = provider ?? new SystemDateTimeProvider();
        var code = VoucherCode.Create(codeRaw, amount);
        var desc = EntityDescription.Create(title, description, note);
        var validity = DiscountValidity.Create(startDateUtc, endDateUtc);
        return new Voucher(code, desc, validity, createdByEmail, p);
    }

    public static Voucher Create(
        VoucherCode code,
        EntityDescription description,
        DiscountValidity validity,
        string createdByEmail,
        IDateTimeProvider? provider = null)
    {
        var p = provider ?? new SystemDateTimeProvider();
        return new Voucher(code, description, validity, createdByEmail, p);
    }

    #endregion

    #region Properties
    public VoucherCode VoucherCode { get; private set; }
    public EntityDescription Description { get; private set; }
    public DiscountValidity DiscountValidity { get; private set; }

    // NEW: quem criou o voucher (capturado de Claims)
    public string CreatedByEmail { get; private set; }

    // Computed convenience
    public string Code => VoucherCode.Value;
    public decimal Amount => VoucherCode.Amount;
    public bool IsUsed => DiscountValidity.IsUsed;
    public bool IsActive => DiscountValidity.IsActive;
    #endregion

    #region Public Methods

    public void UpdateDescription(string title, string? description, string? note)
    {
        EnsureNotUsed();
        Description = EntityDescription.Create(title, description, note);
        Touch();
    }

    public void UpdateCode(string raw, decimal amount)
    {
        EnsureNotUsed();
        VoucherCode = VoucherCode.Update(raw, amount);
        Touch();
    }

    public void UpdateAmount(decimal amount)
    {
        EnsureNotUsed();
        VoucherCode = VoucherCode.WithAmount(amount);
        Touch();
    }

    public void IncreaseAmount(decimal delta)
    {
        EnsureNotUsed();
        if (delta < 0) throw new ArgumentException("Delta não pode ser negativo", nameof(delta));
        VoucherCode = VoucherCode.WithAmount(VoucherCode.Amount + delta);
        Touch();
    }

    public void DecreaseAmount(decimal delta)
    {
        EnsureNotUsed();
        if (delta < 0) throw new ArgumentException("Delta não pode ser negativo", nameof(delta));
        var newValue = VoucherCode.Amount - delta;
        if (newValue < 0) newValue = 0;
        VoucherCode = VoucherCode.WithAmount(newValue);
        Touch();
    }

    public void ApplyPercentageDiscount(decimal percent)
    {
        EnsureNotUsed();
        if (percent < 0) throw new ArgumentException("Percentual não pode ser negativo", nameof(percent));
        if (percent == 0) return;
        var discount = VoucherCode.Amount * (percent / 100m);
        var newValue = VoucherCode.Amount - discount;
        if (newValue < 0) newValue = 0;
        VoucherCode = VoucherCode.WithAmount(decimal.Round(newValue, 2, MidpointRounding.AwayFromZero));
        Touch();
    }

    public void UpdateValidity(DateTime newStartUtc, DateTime newEndUtc)
    {
        EnsureNotUsed(); // não permite alterar após uso
        DiscountValidity = DiscountValidity.Update(newStartUtc, newEndUtc);
        Touch();
    }

    public void Use(DateTime utcNow)
    {
        if (IsUsed) return; // idempotente
        DiscountValidity = DiscountValidity.Use(utcNow);
        Touch();
    }

    public void Redeem(DateTime utcNow) => Use(utcNow);

    #endregion

    #region Private Methods

    private void EnsureNotUsed()
    {
        if (IsUsed)
            throw new InvalidOperationException("Voucher já foi utilizado e não pode ser modificado");
    }

    private void Touch() => Tracker.Update(SystemProvider);

    private static readonly IDateTimeProvider SystemProvider = new SystemDateTimeProvider();

    private sealed class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private static string NormalizeEmail(string? email)
    {
        var e = email?.Trim();
        if (string.IsNullOrWhiteSpace(e))
            throw new ArgumentException("O e-mail de criação é obrigatório.", nameof(email));
        e = e.ToLowerInvariant();
        // validação simples para evitar formatos obviamente inválidos
        if (!e.Contains('@') || e.StartsWith("@") || e.EndsWith("@"))
            throw new ArgumentException("E-mail inválido.", nameof(email));
        return e;
    }

    #endregion
}