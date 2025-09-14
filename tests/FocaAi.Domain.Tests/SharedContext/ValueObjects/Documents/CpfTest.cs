using FocaAi.Domain.SharedContext.ValueObjects.Documents;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects.Documents;

public class CpfTest
{
    // CPF de teste válido (com e sem máscara)
    private const string ValidCpfMasked = "529.982.247-25";
    private const string ValidCpfDigits = "52998224725";

    [Fact]
    public void ShouldCreate_WithValidCpf()
    {
        var cpf = Cpf.Create(ValidCpfMasked);
        Assert.NotNull(cpf);
        Assert.Equal(ValidCpfDigits, cpf.Value); // normalizado para dígitos
    }

    [Fact]
    public void ShouldNormalize_RemoveMaskCharacters()
    {
        var cpf = Cpf.Create("  529.982.247-25  ");
        Assert.Equal(ValidCpfDigits, cpf.Value);
    }

    [Fact]
    public void ShouldThrow_WhenCpfIsNullOrWhitespace()
    {
        Assert.Throws<ArgumentException>(() => Cpf.Create(null!));
        Assert.Throws<ArgumentException>(() => Cpf.Create(""));
        Assert.Throws<ArgumentException>(() => Cpf.Create("   "));
    }

    [Fact]
    public void ShouldThrow_WhenCpfHasInvalidLength_OrNonDigits()
    {
        Assert.Throws<ArgumentException>(() => Cpf.Create("1234567890"));   // 10 dígitos
        Assert.Throws<ArgumentException>(() => Cpf.Create("123456789012")); // 12 dígitos
        Assert.Throws<ArgumentException>(() => Cpf.Create("abc.def.ghi-jk"));
    }

    [Fact]
    public void ShouldThrow_WhenCpfIsInvalidChecksum()
    {
        Assert.Throws<ArgumentException>(() => Cpf.Create("12345678900"));
    }

    [Fact]
    public void ShouldThrow_WhenCpfHasAllSameDigits()
    {
        Assert.Throws<ArgumentException>(() => Cpf.Create("00000000000"));
        Assert.Throws<ArgumentException>(() => Cpf.Create("11111111111"));
        Assert.Throws<ArgumentException>(() => Cpf.Create("22222222222"));
    }

    [Fact]
    public void Equality_ByValue()
    {
        var a = Cpf.Create(ValidCpfMasked);
        var b = Cpf.Create(ValidCpfDigits);
        Assert.Equal(a, b);
        Assert.NotSame(a, b);
    }

    [Fact]
    public void ToString_ShouldReturnDigitsOrFormatted()
    {
        var cpf = Cpf.Create(ValidCpfDigits);
        var asString = cpf.ToString();
        Assert.False(string.IsNullOrWhiteSpace(asString));
    }
}