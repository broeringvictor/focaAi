using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects;

public class PriceTest
{
    private const string NegativeErrorMessage = "Preço não pode ser negativo";
    private const string InvalidValueMessage = "Valor inválido";
    private const string InvalidFormatMessage = "Formato numérico inválido";
    private const string DeltaNegativeMessage = "Delta não pode ser negativo";
    private const string FactorNegativeMessage = "Fator não pode ser negativo";
    private const string PercentNegativeMessage = "Percentual não pode ser negativo";

    [Fact]
    public void ShouldCreate_WithPositiveDecimal()
    {
        var price = Price.Create(10.25m);
        Assert.Equal(10.25m, price.Value);
    }

    [Fact]
    public void ShouldCreate_WithZero()
    {
        var price = Price.Create(0m);
        Assert.True(price.IsZero);
        Assert.Equal(0m, price.Value);
    }

    [Fact]
    public void ShouldExpose_StaticZero()
    {
        var zero = Price.Zero;
        Assert.True(zero.IsZero);
        Assert.Equal(0m, zero.Value);
    }

    [Fact]
    public void ShouldThrow_WhenNegative()
    {
        var ex = Assert.Throws<ArgumentException>(() => Price.Create(-0.01m));
        Assert.Contains(NegativeErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldCreate_FromValidString()
    {
        var price = Price.Create("123.45");
        Assert.Equal(123.45m, price.Value);
    }

    [Fact]
    public void ShouldThrow_FromNullString()
    {
        var ex = Assert.Throws<ArgumentException>(() => Price.Create(null!));
        Assert.Contains(InvalidValueMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_FromWhitespaceString()
    {
        var ex = Assert.Throws<ArgumentException>(() => Price.Create("   "));
        Assert.Contains(InvalidValueMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_FromInvalidFormatString()
    {
        var ex = Assert.Throws<ArgumentException>(() => Price.Create("abc"));
        Assert.Contains(InvalidFormatMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_FromCultureCommaString()
    {
        var ex = Assert.Throws<ArgumentException>(() => Price.Create("10,50")); // InvariantCulture não aceita vírgula
        Assert.Contains(InvalidFormatMessage, ex.Message);
    }

    [Fact]
    public void ShouldRound_ToTwoDecimals_AwayFromZero()
    {
        // 10.005 => 10.01 (AwayFromZero)
        var price = Price.Create(10.005m);
        Assert.Equal(10.01m, price.Value);
    }

    [Fact]
    public void ShouldRound_Down_WhenBelowMidpoint()
    {
        var price = Price.Create(10.0049m);
        Assert.Equal(10.00m, price.Value);
    }

    [Fact]
    public void Increase_ShouldReturnNewInstance()
    {
        var original = Price.Create(10m);
        var increased = original.Increase(2.345m); // normaliza
        Assert.Equal(12.35m, increased.Value);
        Assert.Equal(10m, original.Value); // imutável
    }

    [Fact]
    public void Decrease_ShouldReturnNewInstance()
    {
        var original = Price.Create(10m);
        var decreased = original.Decrease(2.111m);
        Assert.Equal(7.89m, decreased.Value);
        Assert.Equal(10m, original.Value);
    }

    [Fact]
    public void Decrease_ShouldThrow_WhenDeltaNegative()
    {
        var p = Price.Create(10m);
        var ex = Assert.Throws<ArgumentException>(() => p.Decrease(-1m));
        Assert.Contains(DeltaNegativeMessage, ex.Message);
    }

    [Fact]
    public void Decrease_ShouldThrow_WhenResultNegative()
    {
        var p = Price.Create(5m);
        var ex = Assert.Throws<ArgumentException>(() => p.Decrease(6m));
        Assert.Contains(NegativeErrorMessage, ex.Message);
    }

    [Fact]
    public void Multiply_ShouldReturnNewInstance()
    {
        var p = Price.Create(12.34m);
        var multiplied = p.Multiply(2.5m);
        Assert.Equal(30.85m, multiplied.Value);
        Assert.Equal(12.34m, p.Value);
    }

    [Fact]
    public void Multiply_ShouldThrow_WhenFactorNegative()
    {
        var p = Price.Create(10m);
        var ex = Assert.Throws<ArgumentException>(() => p.Multiply(-2m));
        Assert.Contains(FactorNegativeMessage, ex.Message);
    }

    [Fact]
    public void Percentage_ShouldReturnFraction()
    {
        var p = Price.Create(200m);
        var tenPercent = p.Percentage(10m);
        Assert.Equal(20.00m, tenPercent.Value);
    }

    [Fact]
    public void Percentage_ShouldRoundResult()
    {
        var p = Price.Create(123.45m); // * 7% = 8.6415 => 8.64
        var result = p.Percentage(7m);
        Assert.Equal(8.64m, result.Value);
    }

    [Fact]
    public void Percentage_ShouldThrow_WhenNegativePercent()
    {
        var p = Price.Create(50m);
        var ex = Assert.Throws<ArgumentException>(() => p.Percentage(-1m));
        Assert.Contains(PercentNegativeMessage, ex.Message);
    }

    [Fact]
    public void Update_ShouldReplaceValue()
    {
        var p = Price.Create(10m);
        var updated = p.Update(15.678m);
        Assert.Equal(15.68m, updated.Value);
        Assert.Equal(10m, p.Value);
    }

    [Fact]
    public void Implicit_ToDecimal()
    {
        var p = Price.Create(9.99m);
        decimal raw = p;
        Assert.Equal(9.99m, raw);
    }

    [Fact]
    public void Implicit_FromDecimal()
    {
        Price p = 7.777m;
        Assert.Equal(7.78m, p.Value);
    }

    [Fact]
    public void Equality_ByValue()
    {
        var a = Price.Create(10.999m); // => 11.00
        var b = Price.Create(11m);
        Assert.Equal(a, b);
        Assert.NotSame(a, b);
    }

    [Fact]
    public void Inequality_ByDifferentValue()
    {
        var a = Price.Create(10m);
        var b = Price.Create(10.01m);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ShouldFormatTwoDecimalsInvariant()
    {
        var p = Price.Create(12.3m);
        Assert.Equal("12.30", p.ToString());
    }

    [Fact]
    public void ChainOperations_ShouldRemainConsistent()
    {
        var p = Price.Create(10m)
            .Increase(2.255m)     // 12.26
            .Decrease(1.111m)     // 11.15
            .Multiply(1.5m)       // 16.725 => 16.73
            .Percentage(50m);     // 8.365 => 8.37

        Assert.Equal(8.37m, p.Value);
    }
}