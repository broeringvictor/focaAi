using System.ComponentModel.DataAnnotations;
using System.Reflection;
using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;




public class VoucherCodeTest
{
    // Added local copies of expected messages (internal in domain type)
    private const string RequiredErrorMessage = "Código é obrigatório";
    private const string LengthErrorMessage = "O código do voucher deve ter exatamente 6 caracteres";
    private const string InvalidCharsErrorMessage = "O código do voucher deve conter apenas letras e números";
    private const string AmountNegativeErrorMessage = "O valor do voucher deve ser maior ou igual a zero";

    private const string CodeNormalized = "PR0MO5";
    private const string CodeLowerCase = "pr0mo5";
    private const string CodeTooLong = "PROMO250001";
    private const string CodeTooShort = "P1A2";
    private const string CodeInvalidChars = "PR0M$5";

    [Fact]
    public void ShouldCreate_VoucherCode_WithValidCode()
    {
        var voucherCode = VoucherCode.Create(CodeNormalized);
        Assert.NotNull(voucherCode);
        Assert.Equal(CodeNormalized, voucherCode.Value);
    }

    [Fact]
    public void ShouldNormalize_ToUpperCase()
    {
        var voucherCode = VoucherCode.Create(CodeLowerCase);
        Assert.Equal(CodeNormalized, voucherCode.Value);
    }

    [Fact]
    public void ShouldTrim_And_Create()
    {
        var voucherCode = VoucherCode.Create("  pr0mo5  ");
        Assert.Equal(CodeNormalized, voucherCode.Value);
    }

    [Fact]
    public void ShouldThrow_WhenCodeTooLong()
    {
        var ex = Assert.Throws<ArgumentException>(() => VoucherCode.Create(CodeTooLong));
        Assert.Contains(LengthErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenCodeTooShort()
    {
        var ex = Assert.Throws<ArgumentException>(() => VoucherCode.Create(CodeTooShort));
        Assert.Contains(LengthErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenCodeHasInvalidChars()
    {
        var ex = Assert.Throws<ArgumentException>(() => VoucherCode.Create(CodeInvalidChars));
        Assert.Contains(InvalidCharsErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenCodeIsNull()
    {
        var ex = Assert.Throws<ArgumentException>(() => VoucherCode.Create(null!));
        Assert.Contains(RequiredErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenCodeIsWhitespace()
    {
        var ex = Assert.Throws<ArgumentException>(() => VoucherCode.Create("   "));
        Assert.Contains(RequiredErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldSupport_ImplicitConversion_FromString()
    {
        VoucherCode code = CodeNormalized;
        Assert.Equal(CodeNormalized, code.Value);
    }

    [Fact]
    public void ShouldSupport_ImplicitConversion_ToString()
    {
        var code = VoucherCode.Create(CodeNormalized);
        string raw = code;
        Assert.Equal(CodeNormalized, raw);
    }

    [Fact]
    public void Update_ShouldReturnNewValidatedInstance()
    {
        var original = VoucherCode.Create(CodeNormalized);
        var updated = original.Update("PR0MO6");
        Assert.NotEqual(original, updated);
        Assert.Equal("PR0MO6", updated.Value);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var code = VoucherCode.Create(CodeNormalized);
        Assert.Equal(CodeNormalized, code.ToString());
    }

    [Fact]
    public void ShouldHave_RegularExpressionAttribute_WithCorrectPattern()
    {
        var prop = typeof(VoucherCode).GetProperty(nameof(VoucherCode.Value));
        var attr = prop!.GetCustomAttribute<RegularExpressionAttribute>();
        Assert.NotNull(attr);
        // Use literal values (cannot access internal const)
        Assert.Equal("^[A-Z0-9]{6}$", attr!.Pattern);
        Assert.Equal(InvalidCharsErrorMessage, attr.ErrorMessage);
    }

    [Fact]
    public void Amount_ShouldDefault_ToZero()
    {
        var code = VoucherCode.Create(CodeNormalized);
        Assert.Equal(0m, code.Amount);
    }

    [Fact]
    public void ShouldCreate_WithAmount()
    {
        var code = VoucherCode.Create(CodeNormalized, 150.75m);
        Assert.Equal(CodeNormalized, code.Value);
        Assert.Equal(150.75m, code.Amount);
    }

    [Fact]
    public void ShouldThrow_WhenAmountIsNegative()
    {
        var ex = Assert.Throws<ArgumentException>(() => VoucherCode.Create(CodeNormalized, -10m));
        Assert.Contains(AmountNegativeErrorMessage, ex.Message);
    }

    [Fact]
    public void WithAmount_ShouldReturnNewInstance_WithUpdatedAmount()
    {
        var original = VoucherCode.Create(CodeNormalized, 10m);
        var updated = original.WithAmount(25m);
        Assert.NotEqual(original, updated);
        Assert.Equal(10m, original.Amount);
        Assert.Equal(25m, updated.Amount);
        Assert.Equal(original.Value, updated.Value);
    }

    [Fact]
    public void Update_WithAmount_ShouldReturnNewInstance()
    {
        var original = VoucherCode.Create(CodeNormalized, 5m);
        var updated = original.Update("PR0MO6", 9.5m);
        Assert.Equal("PR0MO6", updated.Value);
        Assert.Equal(9.5m, updated.Amount);
        Assert.Equal(5m, original.Amount);
    }

    [Fact]
    public void Amount_Property_ShouldHave_RangeAttribute()
    {
        var prop = typeof(VoucherCode).GetProperty(nameof(VoucherCode.Amount));
        var attr = prop!.GetCustomAttribute<RangeAttribute>();
        Assert.NotNull(attr);
        Assert.Equal(AmountNegativeErrorMessage, attr!.ErrorMessage);
    }
}