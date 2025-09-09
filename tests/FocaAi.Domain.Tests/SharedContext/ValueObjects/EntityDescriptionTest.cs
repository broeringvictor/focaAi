using FocaAi.Domain.PaymentContext.ObjectValues;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.Tests.PaymentContext.ObjectValue;

public class EntityDescriptionTest
{
    private const string TitleRequiredErrorMessage = "O título é obrigatório";

    [Fact]
    public void ShouldCreate_WithValidData()
    {
        var pd = EntityDescription.Create("Promo", "Desconto especial", "Interno");
        Assert.Equal("Promo", pd.Title);
        Assert.Equal("Desconto especial", pd.Description);
        Assert.Equal("Interno", pd.Note);
    }

    [Fact]
    public void ShouldTrim_Inputs()
    {
        var pd = EntityDescription.Create("  Promo  ", "  Desc  ", "  Note  ");
        Assert.Equal("Promo", pd.Title);
        Assert.Equal("Desc", pd.Description);
        Assert.Equal("Note", pd.Note);
    }

    [Fact]
    public void ShouldNormalize_EmptyOptional_ToNull()
    {
        var pd = EntityDescription.Create("Promo", "", "   ");
        Assert.Equal("Promo", pd.Title);
        Assert.Null(pd.Description);
        Assert.Null(pd.Note);
    }

    [Fact]
    public void ShouldNormalize_NullOptional_ToNull()
    {
        var pd = EntityDescription.Create("Promo", null, null);
        Assert.Null(pd.Description);
        Assert.Null(pd.Note);
    }

    [Fact]
    public void ShouldThrow_WhenTitleIsNull()
    {
        var ex = Assert.Throws<ArgumentException>(() => EntityDescription.Create(null!, "Desc", "Note"));
        Assert.Contains(TitleRequiredErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenTitleIsWhitespace()
    {
        var ex = Assert.Throws<ArgumentException>(() => EntityDescription.Create("   ", "Desc", "Note"));
        Assert.Contains(TitleRequiredErrorMessage, ex.Message);
    }

    [Fact]
    public void Update_ShouldReturnNewInstance_WithNewValues()
    {
        var original = EntityDescription.Create("Promo", "Desc", "Note");
        var updated = original.Update("New", "Nova desc", "Nova note");

        Assert.NotSame(original, updated);
        Assert.Equal("Promo", original.Title);
        Assert.Equal("New", updated.Title);
        Assert.Equal("Nova desc", updated.Description);
        Assert.Equal("Nova note", updated.Note);
    }

    [Fact]
    public void Update_ShouldNormalize_NewValues()
    {
        var original = EntityDescription.Create("Promo", "Desc", "Note");
        var updated = original.Update("  New  ", "   ", "   Interno  ");

        Assert.Equal("New", updated.Title);
        Assert.Null(updated.Description);
        Assert.Equal("Interno", updated.Note);
    }

    [Fact]
    public void TwoInstances_WithSameData_ShouldBeEqual_ByValue()
    {
        var a = EntityDescription.Create("Promo", "Desc", "Note");
        var b = EntityDescription.Create("Promo", "Desc", "Note");

        Assert.Equal(a, b);
        Assert.NotSame(a, b);
    }

    [Fact]
    public void Instances_DifferingInNote_ShouldNotBeEqual()
    {
        var a = EntityDescription.Create("Promo", "Desc", "NoteA");
        var b = EntityDescription.Create("Promo", "Desc", "NoteB");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Instances_DifferingInDescription_ShouldNotBeEqual()
    {
        var a = EntityDescription.Create("Promo", "DescA", "Note");
        var b = EntityDescription.Create("Promo", "DescB", "Note");

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Instances_DifferingInTitle_ShouldNotBeEqual()
    {
        var a = EntityDescription.Create("PromoA", "Desc", "Note");
        var b = EntityDescription.Create("PromoB", "Desc", "Note");

        Assert.NotEqual(a, b);
    }
}