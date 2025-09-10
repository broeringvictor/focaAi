using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;

public class OrderStatusTest
{
    [Fact]
    public void Create_ShouldReturnSingleton()
    {
        var s1 = OrderStatus.Create(EOrderStatus.WaitingPayment);
        var s2 = OrderStatus.WaitingPayment;
        Assert.Same(s2, s1);
        Assert.True(s1.IsWaitingPayment);
    }

    [Fact]
    public void Parse_ShouldBeCaseInsensitive()
    {
        var st = OrderStatus.Parse("waitingpayment");
        Assert.True(st.IsWaitingPayment);
    }

    [Fact]
    public void Transition_ValidChain_ShouldSucceed()
    {
        var s = OrderStatus.WaitingPayment
            .TransitionTo(EOrderStatus.WaitingConfirmation)
            .TransitionTo(EOrderStatus.ConfirmedPayment)
            .TransitionTo(EOrderStatus.Refunded);
        Assert.True(s.IsRefunded);
        Assert.True(s.IsTerminal);
    }

    [Fact]
    public void Transition_Invalid_ShouldThrow()
    {
        var s = OrderStatus.WaitingPayment;
        Assert.Throws<InvalidOperationException>(() => s.TransitionTo(EOrderStatus.ConfirmedPayment));
    }

    [Fact]
    public void Cancelled_IsTerminal()
    {
        var s = OrderStatus.Cancelled;
        Assert.True(s.IsTerminal);
        Assert.False(s.CanTransitionTo(EOrderStatus.Refunded));
    }

    [Fact]
    public void TryParse_Invalid_ReturnsFalse()
    {
        var ok = OrderStatus.TryParse("xyz", out var _);
        Assert.False(ok);
    }
}

