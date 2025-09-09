using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;

public class DiscountValidityTest
{
    private const string StartAfterEndErrorMessage = "A data de início não pode ser maior que a data de término";
    private const string AlreadyUsedErrorMessage = "O desconto já foi utilizado";
    private const string NotActiveErrorMessage = "O desconto não está ativo";

    [Fact]
    public void ShouldCreate_Active_WhenInsideWindow()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(-1), now.AddMinutes(1));
        Assert.True(validity.IsActive);
        Assert.False(validity.IsUsed);
        Assert.Null(validity.UsedAtUtc);
    }

    [Fact]
    public void ShouldThrow_WhenStartAfterEnd()
    {
        var now = DateTime.UtcNow;
        var ex = Assert.Throws<ArgumentException>(() =>
            DiscountValidity.Create(now.AddMinutes(5), now.AddMinutes(-5)));
        Assert.Contains(StartAfterEndErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldBeInactive_BeforeWindow()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(1), now.AddMinutes(2));
        Assert.False(validity.IsActive);
        Assert.False(validity.Evaluate(now));
    }

    [Fact]
    public void ShouldBeInactive_AfterWindow()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(-2), now.AddMinutes(-1));
        Assert.False(validity.IsActive);
        Assert.False(validity.Evaluate(now));
    }

    [Fact]
    public void Evaluate_True_OnStartBoundary()
    {
        var start = DateTime.UtcNow.AddSeconds(1);
        var validity = DiscountValidity.Create(start, start.AddMinutes(1));
        Assert.True(validity.Evaluate(start));
    }

    [Fact]
    public void Evaluate_True_OnEndBoundary()
    {
        var now = DateTime.UtcNow;
        var end = now.AddSeconds(5);
        var validity = DiscountValidity.Create(now.AddSeconds(-5), end);
        Assert.True(validity.Evaluate(end));
    }

    [Fact]
    public void Evaluate_False_JustBeforeStart()
    {
        var start = DateTime.UtcNow.AddSeconds(5);
        var validity = DiscountValidity.Create(start, start.AddMinutes(1));
        Assert.False(validity.Evaluate(start.AddMilliseconds(-1)));
    }

    [Fact]
    public void Evaluate_False_JustAfterEnd()
    {
        var now = DateTime.UtcNow;
        var end = now.AddSeconds(5);
        var validity = DiscountValidity.Create(now, end);
        Assert.False(validity.Evaluate(end.AddMilliseconds(1)));
    }

    [Fact]
    public void SingleInstantWindow_BehavesCorrectly()
    {
        var instant = DateTime.UtcNow.AddSeconds(2);
        var validity = DiscountValidity.Create(instant, instant);
        Assert.True(validity.Evaluate(instant));
        Assert.False(validity.Evaluate(instant.AddMilliseconds(-1)));
        Assert.False(validity.Evaluate(instant.AddMilliseconds(1)));
    }

    [Fact]
    public void Use_Sets_IsUsed_And_UsedAt()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddSeconds(-10), now.AddSeconds(10));
        var used = validity.Use(now);
        Assert.True(used.IsUsed);
        Assert.Equal(now, used.UsedAtUtc);
        Assert.False(used.IsActive);
    }

    [Fact]
    public void Use_Throws_IfAlreadyUsed()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddSeconds(-5), now.AddSeconds(5));
        var used = validity.Use(now);
        var ex = Assert.Throws<InvalidOperationException>(() => used.Use(now));
        Assert.Contains(AlreadyUsedErrorMessage, ex.Message);
    }

    [Fact]
    public void Use_Throws_IfOutsideWindow()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(1), now.AddMinutes(2));
        var ex = Assert.Throws<InvalidOperationException>(() => validity.Use(now));
        Assert.Contains(NotActiveErrorMessage, ex.Message);
    }

    [Fact]
    public void Use_AtStartBoundary_Works()
    {
        var start = DateTime.UtcNow.AddSeconds(1);
        var validity = DiscountValidity.Create(start, start.AddMinutes(1));
        var used = validity.Use(start);
        Assert.True(used.IsUsed);
    }

    [Fact]
    public void Use_AtEndBoundary_Works()
    {
        var now = DateTime.UtcNow;
        var end = now.AddMinutes(1);
        var validity = DiscountValidity.Create(now, end);
        var used = validity.Use(end);
        Assert.True(used.IsUsed);
        Assert.Equal(end, used.UsedAtUtc);
    }

    [Fact]
    public void AfterUse_EvaluateAlwaysFalse()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddSeconds(-1), now.AddSeconds(10));
        var used = validity.Use(now);
        Assert.False(used.Evaluate(now));
        Assert.False(used.Evaluate(now.AddSeconds(1)));
    }

    [Fact]
    public void Update_Preserves_UsageState()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(-1), now.AddMinutes(1));
        var used = validity.Use(now);
        var updated = used.Update(now.AddMinutes(-2), now.AddMinutes(2));
        Assert.True(updated.IsUsed);
        Assert.Equal(used.UsedAtUtc, updated.UsedAtUtc);
        Assert.False(updated.IsActive);
    }

    [Fact]
    public void Update_Unused_ChangesWindow()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(-10), now.AddMinutes(-5));
        Assert.False(validity.IsActive);
        var updated = validity.Update(now.AddMinutes(-1), now.AddMinutes(5));
        Assert.True(updated.IsActive);
    }

    [Fact]
    public void Use_ReturnsNewInstance_OriginalUntouched()
    {
        var now = DateTime.UtcNow;
        var original = DiscountValidity.Create(now.AddSeconds(-5), now.AddSeconds(5));
        var used = original.Use(now);
        Assert.False(original.IsUsed);
        Assert.True(used.IsUsed);
    }

    [Fact]
    public void Equality_Considers_UsedState()
    {
        var now = DateTime.UtcNow;
        var a = DiscountValidity.Create(now.AddSeconds(-5), now.AddSeconds(5));
        var b = DiscountValidity.Create(now.AddSeconds(-5), now.AddSeconds(5));
        Assert.Equal(a, b);
        var used = a.Use(now);
        Assert.NotEqual(a, used);
    }

    [Fact]
    public void Normalize_Unspecified_ToUtc()
    {
        var start = new DateTime(2025, 1, 1, 10, 0, 0, DateTimeKind.Unspecified);
        var end = new DateTime(2025, 1, 1, 11, 0, 0, DateTimeKind.Unspecified);
        var validity = DiscountValidity.Create(start, end);
        Assert.Equal(DateTimeKind.Utc, validity.StartDateUtc.Kind);
        Assert.Equal(DateTimeKind.Utc, validity.EndDateUtc.Kind);
    }

    [Fact]
    public void Use_Normalizes_TimeKind()
    {
        var start = DateTime.UtcNow.AddMinutes(-1);
        var end = DateTime.UtcNow.AddMinutes(1);
        var validity = DiscountValidity.Create(start, end);
        var localNow = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Local);
        var used = validity.Use(localNow);
        Assert.Equal(DateTimeKind.Utc, used.UsedAtUtc!.Value.Kind);
    }

    [Fact]
    public void FutureWindow_IsActiveFalse()
    {
        var now = DateTime.UtcNow;
        var validity = DiscountValidity.Create(now.AddMinutes(5), now.AddMinutes(10));
        Assert.False(validity.IsActive);
    }

    [Fact]
    public void DifferentUsedAtUtc_NotEqual()
    {
        var now = DateTime.UtcNow;
        var baseValidity = DiscountValidity.Create(now.AddSeconds(-5), now.AddSeconds(5));
        var used1 = baseValidity.Use(now);
        var used2 = DiscountValidity.Create(now.AddSeconds(-5), now.AddSeconds(5)).Use(now.AddMilliseconds(1));
        Assert.NotEqual(used1, used2);
    }
}