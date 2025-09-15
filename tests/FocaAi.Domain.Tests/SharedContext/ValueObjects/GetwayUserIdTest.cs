using System.Text.Json;
using FocaAi.Domain.PaymentContext.Enums;
using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects;

public class GetwayUserIdTest
{
    // Local copies to avoid referencing internal constants
    private const int MinLen = 3;
    private const int MaxLen = 128;

    [Fact]
    public void Create_WithValidData_Succeeds()
    {
        var vo = GetwayUserId.Create(EPaymentGatway.Stripe, "cust_123-ABC");
        Assert.Equal(EPaymentGatway.Stripe, vo.Gateway);
        Assert.Equal("cust_123-ABC", vo.CustomerId);
    }

    [Fact]
    public void Create_Trims_Input()
    {
        var vo = GetwayUserId.Create(EPaymentGatway.Asaas, "  abc  ");
        Assert.Equal("abc", vo.CustomerId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_NullOrWhitespace_Throws(string? raw)
    {
        Assert.Throws<ArgumentException>(() => GetwayUserId.Create(EPaymentGatway.Stripe, raw!));
    }

    [Fact]
    public void Create_TooShort_Throws()
    {
        var raw = new string('a', MinLen - 1);
        Assert.Throws<ArgumentException>(() => GetwayUserId.Create(EPaymentGatway.Stripe, raw));
    }

    [Fact]
    public void Create_TooLong_Throws()
    {
        var raw = new string('a', MaxLen + 1);
        Assert.Throws<ArgumentException>(() => GetwayUserId.Create(EPaymentGatway.Stripe, raw));
    }

    [Theory]
    [InlineData("abc def")]       // space
    [InlineData("abc$def")]       // invalid char
    [InlineData("ábc")]           // accent
    [InlineData("abc/def")]       // slash
    public void Create_InvalidChars_Throws(string raw)
    {
        Assert.Throws<ArgumentException>(() => GetwayUserId.Create(EPaymentGatway.Stripe, raw));
    }

    [Fact]
    public void TryCreate_Invalid_ReturnsFalse_AndNull()
    {
        var ok = GetwayUserId.TryCreate(EPaymentGatway.Stripe, "ab", out var result);
        Assert.False(ok);
        Assert.Null(result);
    }

    [Fact]
    public void TryCreate_Valid_ReturnsTrue_WithInstance()
    {
        var ok = GetwayUserId.TryCreate(EPaymentGatway.Stripe, "abc-123_ok", out var result);
        Assert.True(ok);
        Assert.NotNull(result);
        Assert.Equal("abc-123_ok", result!.CustomerId);
        Assert.Equal(EPaymentGatway.Stripe, result.Gateway);
    }

    [Fact]
    public void Update_ReturnsNewInstance_WithNewCustomerId_AndSameGateway()
    {
        var original = GetwayUserId.Create(EPaymentGatway.Asaas, "abc");
        var updated = original.Update("xyz-001");

        Assert.NotSame(original, updated);
        Assert.Equal(EPaymentGatway.Asaas, updated.Gateway);
        Assert.Equal("xyz-001", updated.CustomerId);
        Assert.Equal("abc", original.CustomerId); // original unchanged
    }

    [Fact]
    public void Equality_SameGatewayAndId_AreEqual()
    {
        var a = GetwayUserId.Create(EPaymentGatway.AbacatePay, "same.value");
        var b = GetwayUserId.Create(EPaymentGatway.AbacatePay, "same.value");

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Equality_DifferentGatewayOrId_AreNotEqual()
    {
        var a = GetwayUserId.Create(EPaymentGatway.Stripe, "cust");
        var b = GetwayUserId.Create(EPaymentGatway.Asaas, "cust");
        var c = GetwayUserId.Create(EPaymentGatway.Stripe, "cust2");

        Assert.NotEqual(a, b);
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void ToString_ShouldFormat_AsGatewayColonCustomerId()
    {
        var vo = GetwayUserId.Create(EPaymentGatway.Stripe, "C1");
        Assert.Equal("Stripe:C1", vo.ToString());
    }

    [Fact]
    public void Json_RoundTrip_SerializesAndDeserializesCorrectly()
    {
        var original = GetwayUserId.Create(EPaymentGatway.Stripe, "cust_Json-OK");
        var json = JsonSerializer.Serialize(original);
        var back = JsonSerializer.Deserialize<GetwayUserId>(json);

        Assert.NotNull(back);
        Assert.Equal(original, back);
        Assert.Equal("cust_Json-OK", back!.CustomerId);
        Assert.Equal(EPaymentGatway.Stripe, back.Gateway);
    }
}