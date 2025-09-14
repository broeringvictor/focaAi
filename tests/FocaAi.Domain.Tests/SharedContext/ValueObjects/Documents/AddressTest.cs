using FocaAi.Domain.SharedContext.ValueObjects.Documents;
using FocaAi.Domain.SharedContext.Enums;
using Xunit;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects.Documents;

public class AddressTest
{
    [Fact]
    public void ShouldCreate_WithValidData()
    {
        var address = Address.Create(
            street: "Av. Paulista",
            number: "1578",
            city: "São Paulo",
            state: BrazilianStates.SP,
            zipCode: "01310-200",
            complement: "10º andar",
            neighborhood: "Bela Vista"
        );

        Assert.Equal("Av. Paulista", address.Street);
        Assert.Equal("1578", address.Number);
        Assert.Equal("São Paulo", address.City);
        Assert.Equal(BrazilianStates.SP, address.State);
        Assert.Equal("01310200", address.ZipCode); // CEP normalizado para dígitos
        Assert.Equal("10º andar", address.Complement);
        Assert.Equal("Bela Vista", address.Neighborhood);
    }

    [Fact]
    public void ShouldNormalize_ZipCodeRemovingMask_AndTrimStrings()
    {
        var address = Address.Create(
            street: "  Rua A  ",
            number: "  123 ",
            city: "  Cidade ",
            state: BrazilianStates.RJ,
            zipCode: " 01001-000 ",
            neighborhood: "  Centro "
        );

        Assert.Equal("Rua A", address.Street);
        Assert.Equal("123", address.Number);
        Assert.Equal("Cidade", address.City);
        Assert.Equal(BrazilianStates.RJ, address.State);
        Assert.Equal("01001000", address.ZipCode);
        Assert.Equal("Centro", address.Neighborhood);
    }

    [Fact]
    public void ShouldThrow_WhenRequiredFieldsMissing()
    {
        Assert.Throws<ArgumentException>(() => Address.Create("", "Cidade", BrazilianStates.SP, "123", "01001000", neighborhood: "Bairro"));
        Assert.Throws<ArgumentException>(() => Address.Create("Rua", "Cidade", BrazilianStates.SP, "", "01001000", neighborhood: "Bairro"));
        Assert.Throws<ArgumentException>(() => Address.Create("Rua", "", BrazilianStates.SP, "123", "01001000", neighborhood: "Bairro"));
        Assert.Throws<ArgumentException>(() => Address.Create("Rua", "Cidade", BrazilianStates.SP, "123", "", neighborhood: "Bairro"));
        Assert.Throws<ArgumentException>(() => Address.Create("Rua", "Cidade", BrazilianStates.SP, "123", "01001000", neighborhood: ""));
    }

    [Fact]
    public void ShouldThrow_WhenZipCodeInvalid()
    {
        Assert.Throws<ArgumentException>(() => Address.Create("Rua", "Cidade", BrazilianStates.MG, "1", "ABCDEF", neighborhood: "Bairro"));
        Assert.Throws<ArgumentException>(() => Address.Create("Rua", "Cidade", BrazilianStates.MG, "1", "12345", neighborhood: "Bairro")); // tamanho inválido
    }

    [Fact]
    public void Equality_ByValue()
    {
        var a = Address.Create("Rua X", "Cidade", BrazilianStates.PR, "10", "80000-000", neighborhood: "Centro");
        var b = Address.Create("Rua X", "Cidade", BrazilianStates.PR, "10", "80000000", neighborhood: "Centro");
        Assert.Equal(a, b);
        Assert.NotSame(a, b);
    }
}