using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;

public class PaymentGatewayTest
{
    [Fact]
    public void ShouldCreate_ShouldReturnSingletonInstance()
    {
        var g1 = PaymentGateway.Create(EPaymentGatway.Stripe);
        var g2 = PaymentGateway.Stripe;
        Assert.Same(g2, g1);
        Assert.True(g1.IsStripe);
        Assert.False(g1.IsAbacatePay);
    }

    [Fact]
    public void ShouldParse_ShouldBeCaseInsensitive()
    {
        var g = PaymentGateway.Parse("stripe");
        Assert.True(g.IsStripe);
    }

    [Fact]
    public void ShouldTryParse_Invalid_ShouldReturnFalse()
    {
        var ok = PaymentGateway.TryParse("inexistente", out var gw);
        Assert.False(ok);
        Assert.Null(gw);
    }

    [Fact]
    public void ShouldFromInt_ShouldReturnGateway()
    {
        var g = PaymentGateway.FromInt((int)EPaymentGatway.AbacatePay);
        Assert.True(g.IsAbacatePay);
    }

    [Fact]
    public void ShouldSupportsCapabilities_Stripe()
    {
        var g = PaymentGateway.Stripe;
        Assert.True(g.SupportsRefunds());
        Assert.True(g.SupportsWebhookConfirmation());
    }

    [Fact]
    public void ShouldSupportsCapabilities_AbacatePay()
    {
        var g = PaymentGateway.AbacatePay;
        Assert.False(g.SupportsRefunds());
        Assert.False(g.SupportsWebhookConfirmation());
    }

    [Fact]
    public void ShouldAll_ShouldContainBoth()
    {
        Assert.Contains(PaymentGateway.Stripe, PaymentGateway.All);
        Assert.Contains(PaymentGateway.AbacatePay, PaymentGateway.All);
    }

    [Fact]
    public void ShouldInvalidParse_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => PaymentGateway.Parse("__invalid__"));
    }
}
