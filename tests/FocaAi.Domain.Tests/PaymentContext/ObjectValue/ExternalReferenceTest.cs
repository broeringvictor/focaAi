using FocaAi.Domain.PaymentContext.ObjectValues;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;

public class ExternalReferenceTest
{
    [Fact]
    public void Create_ShouldNormalizeAndValidate()
    {
        var r = ExternalReference.Create("abc_def-12");
        Assert.Equal("ABC_DEF-12".ToUpperInvariant(), r.Value);
    }

    [Fact]
    public void Create_InvalidChars_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => ExternalReference.Create("inv@lid"));
    }

    [Fact]
    public void Create_Short_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => ExternalReference.Create("abc"));
    }

    [Fact]
    public void Generate_Default_ShouldHaveLength16()
    {
        var r = ExternalReference.Generate();
        Assert.Equal(16, r.Value.Length);
    }

    [Fact]
    public void Generate_CustomLength_ShouldRespectBounds()
    {
        var r = ExternalReference.Generate(8);
        Assert.Equal(8, r.Value.Length);
        var min = ExternalReference.Generate(2); // ajusta para 6
        Assert.Equal(6, min.Value.Length);
        var max = ExternalReference.Generate(100); // ajusta para 32
        Assert.Equal(32, max.Value.Length);
    }

    [Fact]
    public void Update_ShouldReturnNewInstance()
    {
        var r1 = ExternalReference.Generate();
        var r2 = r1.Update("ABCDEFGH");
        Assert.NotEqual(r1.Value, r2.Value);
        Assert.Equal("ABCDEFGH", r2.Value);
    }
}

