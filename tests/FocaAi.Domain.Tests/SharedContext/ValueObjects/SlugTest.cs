using System.ComponentModel.DataAnnotations;
using System.Reflection;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.Tests.SharedContext.ValueObjects;

public class SlugTest
{
    // Local copies (internals not visible)
    private const string RequiredErrorMessage = "Slug é obrigatório";
    private const string InvalidErrorMessage = "Slug contém caracteres inválidos";
    private const string SeoDescriptionTooLongMessage = "SeoDescription excede o tamanho máximo de 160 caracteres";
    private const string Pattern = "^[a-z0-9]+(?:-[a-z0-9]+)*$";
    private const int SeoDescriptionMaxLength = 160;

    [Fact]
    public void ShouldCreate_WithValidSimpleText()
    {
        var slug = Slug.Create("Produto Novo");
        Assert.Equal("produto-novo", slug.Value);
        Assert.Null(slug.SeoDescription);
    }

    [Fact]
    public void ShouldRemoveAccents_And_Lowercase()
    {
        var slug = Slug.Create("Café com Leite");
        Assert.Equal("cafe-com-leite", slug.Value);
    }

    [Fact]
    public void ShouldCollapseMultipleSeparators()
    {
        var slug = Slug.Create("  A___B///C..D   ");
        Assert.Equal("a-b-c-d", slug.Value);
    }

    [Fact]
    public void ShouldTrimTrailingHyphenSources()
    {
        var slug = Slug.Create("Nome///");
        Assert.Equal("nome", slug.Value);
    }

    [Fact]
    public void ShouldIgnoreSpecialCharacters()
    {
        var slug = Slug.Create("Produto!!! Novo *** Incrível???");
        Assert.Equal("produto-novo-incrivel", slug.Value);
    }

    [Fact]
    public void ShouldThrow_WhenInputIsNull()
    {
        var ex = Assert.Throws<ArgumentException>(() => Slug.Create(null!));
        Assert.Contains(RequiredErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenInputIsWhitespace()
    {
        var ex = Assert.Throws<ArgumentException>(() => Slug.Create("   "));
        Assert.Contains(RequiredErrorMessage, ex.Message);
    }

    [Fact]
    public void ShouldThrow_WhenNormalizationResultsEmpty()
    {
        var ex = Assert.Throws<ArgumentException>(() => Slug.Create("!!!***///"));
        Assert.Contains(InvalidErrorMessage, ex.Message);
    }

    [Fact]
    public void ImplicitConversion_FromString()
    {
        Slug slug = "Produto Novo";
        Assert.Equal("produto-novo", slug.Value);
    }

    [Fact]
    public void ImplicitConversion_ToString()
    {
        var slug = Slug.Create("Teste de Conversão");
        string value = slug;
        Assert.Equal("teste-de-conversao", value);
    }

    [Fact]
    public void UpdateValue_ShouldChangeOnlySlug()
    {
        var slug = Slug.Create("Produto Novo", "Descrição SEO");
        var updated = slug.UpdateValue("Novo Produto Legal");
        Assert.Equal("novo-produto-legal", updated.Value);
        Assert.Equal(slug.SeoDescription, updated.SeoDescription);
        Assert.Equal("produto-novo", slug.Value); // original intact
    }

    [Fact]
    public void UpdateSeo_ShouldChangeOnlySeo()
    {
        var slug = Slug.Create("Produto Novo", "Descrição Antiga");
        var updated = slug.UpdateSeo(" Nova   descrição   SEO  ");
        Assert.Equal("produto-novo", updated.Value);
        Assert.Equal("Nova descrição SEO", updated.SeoDescription);
        Assert.Equal("Descrição Antiga", slug.SeoDescription);
    }

    [Fact]
    public void Update_BothValues()
    {
        var slug = Slug.Create("Produto", "Desc");
        var updated = slug.Update("Produto X", "Nova desc");
        Assert.Equal("produto-x", updated.Value);
        Assert.Equal("Nova desc", updated.SeoDescription);
    }

    [Fact]
    public void SeoDescription_ShouldNormalizeSpaces()
    {
        var slug = Slug.Create("Produto", "   Uma   descrição   SEO   legal   ");
        Assert.Equal("Uma descrição SEO legal", slug.SeoDescription);
    }

    [Fact]
    public void SeoDescription_EmptyOrWhitespace_BecomesNull()
    {
        var a = Slug.Create("Produto", "");
        var b = Slug.Create("Produto", "   ");
        Assert.Null(a.SeoDescription);
        Assert.Null(b.SeoDescription);
    }

    [Fact]
    public void SeoDescription_ShouldThrow_WhenTooLong()
    {
        var longText = new string('a', SeoDescriptionMaxLength + 1);
        var ex = Assert.Throws<ArgumentException>(() => Slug.Create("Produto", longText));
        Assert.Contains(SeoDescriptionTooLongMessage, ex.Message);
    }

    [Fact]
    public void Equality_ByValue()
    {
        var a = Slug.Create("Produto Novo", "Desc legal");
        var b = Slug.Create("Produto Novo", "Desc legal");
        Assert.Equal(a, b);
        Assert.NotSame(a, b);
    }

    [Fact]
    public void Inequality_WhenSeoDiffers()
    {
        var a = Slug.Create("Produto Novo", "Desc A");
        var b = Slug.Create("Produto Novo", "Desc B");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Inequality_WhenValueDiffers()
    {
        var a = Slug.Create("Produto A", "Desc");
        var b = Slug.Create("Produto B", "Desc");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        var slug = Slug.Create("Produto Teste");
        Assert.Equal("produto-teste", slug.ToString());
    }

    [Fact]
    public void ShouldHave_DataAnnotations_OnValue()
    {
        var prop = typeof(Slug).GetProperty(nameof(Slug.Value));
        var req = prop!.GetCustomAttribute<RequiredAttribute>();
        var regex = prop.GetCustomAttribute<RegularExpressionAttribute>();
        Assert.NotNull(req);
        Assert.Equal(RequiredErrorMessage, req!.ErrorMessage);
        Assert.NotNull(regex);
        Assert.Equal(Pattern, regex!.Pattern);
        Assert.Equal(InvalidErrorMessage, regex.ErrorMessage);
    }

    [Fact]
    public void ShouldHave_DataAnnotations_OnSeoDescription()
    {
        var prop = typeof(Slug).GetProperty(nameof(Slug.SeoDescription));
        var max = prop!.GetCustomAttribute<MaxLengthAttribute>();
        Assert.NotNull(max);
        Assert.Equal(SeoDescriptionMaxLength, max!.Length);
        Assert.Equal(SeoDescriptionTooLongMessage, max.ErrorMessage);
    }
}