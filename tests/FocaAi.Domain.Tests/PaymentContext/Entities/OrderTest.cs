using FocaAi.Domain.IdentityContext.Entities;
using FocaAi.Domain.PaymentContext.Entities;
using FocaAi.Domain.PaymentContext.Events;
using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.Tests.PaymentContext.Entities;

public class OrderTest
{
    private static Product NewProduct(string title, decimal amount)
        => Product.Create(title, $"desc {title}", null, title.ToLowerInvariant(), amount);

    private static ExtendIdentityUser NewUser() => new() { Id = Guid.NewGuid(), Email = "user@test.local" };

    [Fact]
    public void ShouldCreate_ShouldInitializeTotals_AndInitialEvent()
    {
        var user = NewUser();
        var p1 = NewProduct("ProdA", 10m);
        var p2 = NewProduct("ProdB", 20m);
        var order = Order.Create(user, "Pedido X", "desc", null, new[] { p1, p2 }, PaymentGateway.Stripe);

        Assert.Equal(30m, order.Subtotal.Value);
        Assert.Equal(0m, order.Discount.Value);
        Assert.Equal(30m, order.Total.Value);
        var events = order.GetDomainEvents();
        Assert.Contains(events, e => e.GetType().Name == nameof(OrderWaitingPaymentDomainEvent));
    }

    [Fact]
    public void ShouldApplyVoucher_ShouldReduceTotal_ButNotNegative()
    {
        var user = NewUser();
        var p = NewProduct("ProdA", 15m);
        var order = Order.Create(user, "Pedido", null, null, new[] { p }, PaymentGateway.AbacatePay);
        var voucher = Voucher.Create(VoucherCode.Create("ABC123", 50m), EntityDescription.Create("v","d",null), DiscountValidity.Create(DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(10)), new SystemDateTimeProvider());

        order.ApplyVoucher(voucher);

        Assert.Equal(15m, order.Subtotal.Value);
        Assert.Equal(15m, order.Discount.Value); // limitada ao subtotal
        Assert.Equal(0m, order.Total.Value);
    }

    [Fact]
    public void ShouldStatusFlow_ShouldRaiseEvents_ForEachTransition()
    {
        var user = NewUser();
        var p = NewProduct("ProdA", 10m);
        var order = Order.Create(user, "Pedido", null, null, new[] { p }, PaymentGateway.Stripe);
        order.UpdateStatus(EOrderStatus.WaitingConfirmation);
        order.MarkPaymentConfirmed();
        order.MarkRefunded();

        var events = order.GetDomainEvents();
        Assert.Contains(events, e => e.GetType().Name == nameof(OrderWaitingConfirmationDomainEvent));
        Assert.Contains(events, e => e.GetType().Name == nameof(OrderConfirmedPaymentDomainEvent));
        Assert.Contains(events, e => e.GetType().Name == nameof(OrderRefundedDomainEvent));
        Assert.Contains(events, e => e.GetType().Name == nameof(OrderStatusChangedDomainEvent));
    }

    [Fact]
    public void ShouldCancel_ShouldRaiseCancelledEvent()
    {
        var user = NewUser();
        var p = NewProduct("ProdA", 10m);
        var order = Order.Create(user, "Pedido", null, null, new[] { p }, PaymentGateway.Stripe);
        order.Cancel();
        var events = order.GetDomainEvents();
        Assert.Contains(events, e => e.GetType().Name == nameof(OrderCancelledDomainEvent));
    }

    [Fact]
    public void ShouldInvalidTransition_ShouldThrow()
    {
        var user = NewUser();
        var p = NewProduct("ProdA", 10m);
        var order = Order.Create(user, "Pedido", null, null, new[] { p }, PaymentGateway.Stripe);
        // WaitingPayment -> ConfirmedPayment direto não permitido
        Assert.Throws<InvalidOperationException>(() => order.MarkPaymentConfirmed());
    }

    private sealed class SystemDateTimeProvider : FocaAi.Domain.SharedContext.Abstractions.IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}