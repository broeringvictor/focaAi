using FocaAi.Domain.SharedContext.ValueObjects.Documents;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects.Documents;

public class PersonalDataTest
{
    [Fact]
    public void ShouldCreate_WithValidData_Minimal()
    {
        var pd = PersonalData.Create(
            firstName: " João ",
            lastName: " Silva ",
            nationality: " BR "
            // birthDate opcional, se existir no VO
        );

        Assert.Equal("João", pd.FirstName);
        Assert.Equal("Silva", pd.LastName);
        Assert.Equal("BR", pd.Nationality);
        Assert.Equal("João Silva", pd.FullName);
    }

    [Fact]
    public void ShouldNormalize_Trim_AndNullEmptyOptionals()
    {
        var pd = PersonalData.Create(
            firstName: "  Ana  ",
            lastName: "  ",
            nationality: "BR"
        );

        Assert.Equal("Ana", pd.FirstName);
        Assert.Null(pd.LastName); // vazio => null
        Assert.Equal("BR", pd.Nationality);
        Assert.Equal("Ana", pd.FullName); // sem sobrenome, usa apenas o primeiro nome
    }

    [Fact]
    public void ShouldThrow_WhenNationalityMissing()
    {
        Assert.Throws<ArgumentException>(() => PersonalData.Create("João", "Silva", ""));
        Assert.Throws<ArgumentException>(() => PersonalData.Create("João", "Silva", "   "));
    }

    [Fact]
    public void Equality_ByValue()
    {
        var a = PersonalData.Create("Joao", "Silva", "BR");
        var b = PersonalData.Create("Joao", "Silva", "BR");
        Assert.Equal(a, b);
        Assert.NotSame(a, b);
        Assert.Equal("Joao Silva", a.FullName);
    }

    [Fact]
    public void ShouldThrow_WhenFirstNameMissing()
    {
        Assert.Throws<ArgumentException>(() => PersonalData.Create("", "Silva", "BR"));
        Assert.Throws<ArgumentException>(() => PersonalData.Create("   ", "Silva", "BR"));
    }

    [Fact]
    public void ShouldCollapse_InternalSpaces_InNames()
    {
        var pd = PersonalData.Create(
            firstName: "  Maria   Clara  ",
            lastName: "  dos   Santos   Silva ",
            nationality: "  BR "
        );

        Assert.Equal("Maria Clara", pd.FirstName);
        Assert.Equal("dos Santos Silva", pd.LastName);
        Assert.Equal("BR", pd.Nationality);
        Assert.Equal("Maria Clara dos Santos Silva", pd.FullName);
    }

    [Fact]
    public void Update_ShouldRecalculateFullName_WhenFirstOrLastNameChanges()
    {
        var original = PersonalData.Create("Ana", "Souza", "BR");

        var withoutLast = original.Update(lastName: "   "); // remove sobrenome
        Assert.Equal("Ana", withoutLast.FullName);
        Assert.Null(withoutLast.LastName);
        Assert.Equal("BR", withoutLast.Nationality);

        var changedFirst = withoutLast.Update(firstName: " Ana  Paula ");
        Assert.Equal("Ana Paula", changedFirst.FirstName);
        Assert.Equal("Ana Paula", changedFirst.FullName);
        Assert.Null(changedFirst.LastName);

        var addedLast = changedFirst.Update(lastName: "  Lima  ");
        Assert.Equal("Lima", addedLast.LastName);
        Assert.Equal("Ana Paula Lima", addedLast.FullName);
    }

    [Fact]
    public void Update_ShouldBeImmutable()
    {
        var original = PersonalData.Create("João", "Silva", "BR");
        var updated = original.Update(firstName: " João  Pedro ");

        Assert.Equal("João Silva", original.FullName); // original intact
        Assert.Equal("João Pedro Silva", updated.FullName);
        Assert.NotSame(original, updated);
    }

    [Fact]
    public void Inequality_ByDifferentNationality()
    {
        var a = PersonalData.Create("Carla", "Dias", "BR");
        var b = PersonalData.Create("Carla", "Dias", "PT");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ShouldReturnFullName()
    {
        var pd = PersonalData.Create(" Luiza ", "  Santos  ", "BR");
        Assert.Equal(pd.FullName, pd.ToString());
        Assert.Equal("Luiza Santos", pd.ToString());
    }
}