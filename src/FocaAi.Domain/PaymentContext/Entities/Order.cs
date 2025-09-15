using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Domain.SharedContext.Aggregates.Abstractions;
using FocaAi.Domain.SharedContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;
using FocaAi.Domain.SharedContext.Abstractions;
using FocaAi.Domain.PaymentContext.Enums; // para EOrderStatus
using FocaAi.Domain.PaymentContext.Events; // eventos de domínio

namespace FocaAi.Domain.PaymentContext.Entities;

/// <summary>
/// Entidade agregada de Pedido (Order) responsável por representar a intenção de compra e seu ciclo de vida.
/// <para>Características:</para>
/// <list type="bullet">
///   <item><description>Contém produtos, voucher opcional e cálculo automático de Subtotal / Discount / Total.</description></item>
///   <item><description>Estados controlados via <see cref="OrderStatus"/> (Value Object) e enum <see cref="EOrderStatus"/>.</description></item>
///   <item><description>Dispara eventos de domínio específicos para cada transição de status e um evento genérico (<see cref="OrderStatusChangedDomainEvent"/>).</description></item>
///   <item><description>Suporta referência interna curta (<see cref="ReferenceCode"/>) e referência externa de gateway (<see cref="ExternalReference"/>).</description></item>
///   <item><description>Protege modificações quando em estado terminal (Cancelled / Refunded).</description></item>
///   <item><description>Métodos utilitários: Add/RemoveProduct, Apply/RemoveVoucher, UpdateStatus, Cancel, MarkPaymentConfirmed, MarkRefunded.</description></item>
/// </list>
/// </summary>
public class Order : Entity, IAggregateRoot
{
    #region Constructors
    private Order() : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create()){}

    private Order(
        ExtendIdentityUser user,
        IEnumerable<Product> products,
        PaymentGateway gateway,
        Voucher? voucher,
        ReferenceCode referenceCode,
        OrderStatus status)
        : base(Guid.CreateVersion7(), SharedContext.ValueObjects.Tracker.Create())
    {
        UserId = user.Id;
        User = user;

        Products = products?.ToList() ?? new();
        PaymentGateway = gateway;
        Voucher = voucher;
        ReferenceCode = referenceCode;
        Status = status;
        RecalculateTotals();

        // Evento inicial (status WaitingPayment)
        RaiseDomainEvent(new OrderWaitingPaymentDomainEvent(Id, DateTime.UtcNow));

        // Novo: evento de criação da ordem com dados mínimos (domínio)
        RaiseDomainEvent(new OrderCreatedDomainEvent(
            Id,
            PaymentGateway.Selected,
            Total.Value,
            DateTime.UtcNow));
    }
    #endregion
    
    #region Factories
    public static Order Create(
        ExtendIdentityUser user,
        IEnumerable<Product> products,
        PaymentGateway gateway,
        Voucher? voucher = null,
        ReferenceCode? referenceCode = null)
    {
        var status = OrderStatus.WaitingPayment;
        var refCode = referenceCode ?? ReferenceCode.Generate();
        return new Order(user, products, gateway, voucher, refCode, status);
    }

    // Novo: criar a partir do enum do gateway (facilita no handler)
    public static Order Create(
        ExtendIdentityUser user,
        IEnumerable<Product> products,
        EPaymentGatway gateway,
        Voucher? voucher = null,
        ReferenceCode? referenceCode = null)
        => Create(user, products, PaymentGateway.Create(gateway), voucher, referenceCode);

    // Novo: criar a partir do nome do gateway (ex.: "Stripe")
    public static Order Create(
        ExtendIdentityUser user,
        IEnumerable<Product> products,
        string gatewayName,
        Voucher? voucher = null,
        ReferenceCode? referenceCode = null)
        => Create(user, products, PaymentGateway.Parse(gatewayName), voucher, referenceCode);
    #endregion
    
    #region Properties

    public Guid UserId { get; private set; }
    public ExtendIdentityUser User { get; private set; } = null!;
    public Voucher? Voucher { get; private set; }
    
    public List<Product> Products { get; private set; } = new();

    // Totais
    public Amount Subtotal { get; private set; } = Amount.Zero;
    public Amount Discount { get; private set; } = Amount.Zero;
    public Amount Total { get; private set; } = Amount.Zero;

    public ReferenceCode ReferenceCode { get; private set; } = null!;
    public ExternalReference? ExternalReference { get; private set; }
    
    public PaymentGateway PaymentGateway { get; private set; } = null!;
    public OrderStatus Status { get; private set; } = null!;
    #endregion

    #region Public Methods

    public void AddProduct(Product product)
    {
        EnsureMutable();
        if (product is null) throw new ArgumentNullException(nameof(product));
        Products.Add(product);
        RecalculateTotals();
        Touch();
    }

    public void RemoveProduct(Guid productId)
    {
        EnsureMutable();
        var removed = Products.RemoveAll(p => p.Id == productId);
        if (removed > 0)
        {
            RecalculateTotals();
            Touch();
        }
    }

    public void ApplyVoucher(Voucher voucher)
    {
        EnsureMutable();
        Voucher = voucher ?? throw new ArgumentNullException(nameof(voucher));
        RecalculateTotals();
        Touch();
    }

    public void RemoveVoucher()
    {
        EnsureMutable();
        Voucher = null;
        RecalculateTotals();
        Touch();
    }

    public void SetPaymentGateway(PaymentGateway gateway)
    {
        EnsureMutable();
        PaymentGateway = gateway;
        Touch();
    }

    // Novo: setar gateway via enum (handler pode receber EPaymentGatway)
    public void SetPaymentGateway(EPaymentGatway gateway)
    {
        EnsureMutable();
        PaymentGateway = PaymentGateway.Create(gateway);
        Touch();
    }

    // Novo: setar gateway via string (handler pode receber string do request)
    public void SetPaymentGateway(string gatewayName)
    {
        EnsureMutable();
        PaymentGateway = PaymentGateway.Parse(gatewayName);
        Touch();
    }

    public void SetReferenceCode(ReferenceCode code)
    {
        EnsureMutable();
        ReferenceCode = code; // permite regenerar antes de confirmar
        Touch();
    }

    public void SetExternalReference(ExternalReference external)
    {
        // Pode ser definido após criação (ex: após criar PaymentIntent). Permite atualizar enquanto não terminal.
        if (Status.IsTerminal) return; // idempotente / ignore
        ExternalReference = external;
        Touch();
    }

    public void UpdateStatus(EOrderStatus next)
    {
        var previous = Status;
        var newStatus = Status.TransitionTo(next);
        Status = newStatus;
        RaiseDomainEvent(new OrderStatusChangedDomainEvent(Id, previous.Value, newStatus.Value, DateTime.UtcNow));
        RaiseSpecificStatusEvent(newStatus.Value);
        Touch();
    }

    public void Cancel() => UpdateStatus(EOrderStatus.Cancelled);

    public void MarkPaymentConfirmed() => UpdateStatus(EOrderStatus.ConfirmedPayment);

    public void MarkRefunded() => UpdateStatus(EOrderStatus.Refunded);

    #endregion

    #region Private Methods
    private void RecalculateTotals()
    {
        var subtotalDecimal = Products.Sum(p => p.Amount.Value);
        Subtotal = Amount.Create(subtotalDecimal);

        var voucherAmount = Voucher?.VoucherCode.Amount ?? 0m;
        if (voucherAmount > subtotalDecimal)
            voucherAmount = subtotalDecimal; // evita total negativo
        Discount = Amount.Create(voucherAmount);

        Total = Amount.Create(subtotalDecimal - voucherAmount);
    }

    private void EnsureMutable()
    {
        if (Status.IsTerminal)
            throw new InvalidOperationException("Pedido em estado terminal não pode ser modificado.");
    }

    private void Touch() => Tracker.Update(SystemProvider);

    private static readonly IDateTimeProvider SystemProvider = new SystemDateTimeProvider();
    private sealed class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }

    private void RaiseSpecificStatusEvent(EOrderStatus status)
    {
        var now = DateTime.UtcNow;
        switch (status)
        {
            case EOrderStatus.WaitingPayment:
                RaiseDomainEvent(new OrderWaitingPaymentDomainEvent(Id, now));
                break;
            case EOrderStatus.WaitingConfirmation:
                RaiseDomainEvent(new OrderWaitingConfirmationDomainEvent(Id, now));
                break;
            case EOrderStatus.ConfirmedPayment:
                RaiseDomainEvent(new OrderConfirmedPaymentDomainEvent(Id, now));
                break;
            case EOrderStatus.Cancelled:
                RaiseDomainEvent(new OrderCancelledDomainEvent(Id, now));
                break;
            case EOrderStatus.Refunded:
                RaiseDomainEvent(new OrderRefundedDomainEvent(Id, now));
                break;
        }
    }
    #endregion
}