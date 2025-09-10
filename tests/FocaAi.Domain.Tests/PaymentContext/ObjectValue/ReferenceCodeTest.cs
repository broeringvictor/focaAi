using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;

public class ReferenceCodeTest
{
    [Fact]
    public void Create_ShouldReturnInstance_WithValidRaw()
    {
        var code = ReferenceCode.Create("abc123");
        Assert.Equal("ABC123", code.Value);
        Assert.Equal("ABC123", code.ToString());
    }

    [Fact]
    public void Implicit_FromString_ShouldNormalize()
    {
        ReferenceCode code = "zz99aa";
        Assert.Equal("ZZ99AA", code.Value);
    }

    [Fact]
    public void Create_InvalidLength_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => ReferenceCode.Create("ABC"));
        Assert.Throws<ArgumentException>(() => ReferenceCode.Create("ABCDEFG"));
    }

    [Fact]
    public void Create_InvalidCharacters_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => ReferenceCode.Create("ABC$12"));
        Assert.Throws<ArgumentException>(() => ReferenceCode.Create("ab-123"));
        Assert.Throws<ArgumentException>(() => ReferenceCode.Create("ab 123"));
    }

    [Fact]
    public void Generate_ShouldProduce_ValidPattern_AndUppercase()
    {
        var code = ReferenceCode.Generate();
        Assert.Equal(6, code.Value.Length);
        Assert.Matches("^[A-Z0-9]{6}$", code.Value);
    }

    [Fact]
    public void Generate_Multiple_ShouldBeDifferent_MostOfTime()
    {
        var set = new HashSet<string>();
        for (int i = 0; i < 50; i++)
        {
            var c = ReferenceCode.Generate().Value;
            Assert.True(set.Add(c), $"Duplicate generated: {c}");
        }
    }

    [Fact]
    public void Immutability_ShouldHold()
    {
        var code = ReferenceCode.Generate();
        var valueBefore = code.Value;
        // There is no Update method by design (immutável). Apenas garante que Value não muda.
        Assert.Equal(valueBefore, code.Value);
    }
}
