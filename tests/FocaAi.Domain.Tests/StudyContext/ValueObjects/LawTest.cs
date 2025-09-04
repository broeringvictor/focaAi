using System;
using Xunit;
using FocaAi.Domain.StudyContext.Enums;
using FocaAi.Domain.StudyContext.ValueObjects;

namespace FocaAi.Domain.Tests.StudyContext.ValueObjects;

public class LawTest
{
    [Fact]
    public void ShouldCreate_MinimalLaw()
    {
        var law = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88");
        Assert.NotNull(law);
        Assert.Equal("CONSTITUICAO_FEDERAL:88", law.FullCanonical);
        Assert.Null(law.Article);
        Assert.Null(law.SubdivisionType);
        Assert.Null(law.SubdivisionValue);
    }

    [Fact]
    public void ShouldCreate_WithArticle()
    {
        var law = Law.Create(LawSource.LEI_ORDINARIA, "8.666/93", "37", null, null);
        Assert.Equal(37, law.Article);
        Assert.Contains("Art.37", law.FullCanonical);
    }

    [Fact]
    public void ShouldNormalize_ParagrafoNumero()
    {
        var law = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "37", LawSubdivisionType.PARAGRAFO, "6º");
        Assert.Equal("6º", law.SubdivisionValue);
        Assert.Equal("6", law.NormalizedSubdivisionValue);
        Assert.Contains("§6º", law.FullCanonical);
    }

    [Theory]
    [InlineData("unico")]
    [InlineData("ÚNICO")]
    [InlineData("Único")]
    [InlineData("Unico")]
    public void ShouldNormalize_ParagrafoUnico(string input)
    {
        var law = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "5", LawSubdivisionType.PARAGRAFO, input);
        Assert.Equal("UNICO", law.NormalizedSubdivisionValue);
    }

    [Theory]
    [InlineData("IV", "4")]
    [InlineData("iv", "4")]
    [InlineData("X", "10")]
    public void ShouldNormalize_IncisoRomanToNumber(string roman, string expected)
    {
        var law = Law.Create(LawSource.CODIGO_PENAL, "Decreto-Lei 2.848/40", "121", LawSubdivisionType.INCISO, roman);
        Assert.Equal(expected, law.NormalizedSubdivisionValue);
    }

    [Fact]
    public void ShouldKeep_IncisoInvalidRoman_AsIs()
    {
        var law = Law.Create(LawSource.CODIGO_PENAL, "Decreto-Lei 2.848/40", "121", LawSubdivisionType.INCISO, "ABC");
        Assert.Equal("ABC", law.SubdivisionValue?.ToUpperInvariant());
        Assert.Equal("ABC", law.NormalizedSubdivisionValue);
    }

    [Theory]
    [InlineData("a", "A")]
    [InlineData("B", "B")]
    public void ShouldNormalize_Alinea(string raw, string expected)
    {
        var law = Law.Create(LawSource.CODIGO_CIVIL, "10.406/02", "104", LawSubdivisionType.ALINEA, raw);
        Assert.Equal(expected, law.NormalizedSubdivisionValue);
    }

    [Fact]
    public void ShouldNormalize_ItemDigits()
    {
        var law = Law.Create(LawSource.CODIGO_TRIBUTARIO_NACIONAL, "5.172/66", "150", LawSubdivisionType.ITEM, "12");
        Assert.Equal("12", law.NormalizedSubdivisionValue);
    }

    [Fact]
    public void ShouldIgnore_Value_WhenCaput()
    {
        var law = Law.Create(LawSource.CODIGO_PROCESSO_CIVIL, "13.105/15", "1", LawSubdivisionType.CAPUT, "qualquer");
        Assert.Equal(LawSubdivisionType.CAPUT, law.SubdivisionType);
        Assert.Null(law.SubdivisionValue);            // deve descartar
        Assert.Null(law.NormalizedSubdivisionValue);  // normalizado nulo
        Assert.EndsWith("caput", law.FullCanonical);
    }

    [Fact]
    public void ShouldTreat_NonNumericArticle_AsNull()
    {
        var law = Law.Create(LawSource.LEI_ORDINARIA, "12.846/13", "ABC", null, null);
        Assert.Null(law.Article);
        Assert.DoesNotContain("Art.", law.FullCanonical);
    }

    [Fact]
    public void ShouldThrow_WhenInstrumentInvalid()
    {
        Assert.Throws<ArgumentException>(() =>
            Law.Create(LawSource.LEI_ORDINARIA, "   ", "1", null, null));
    }

    [Fact]
    public void Equality_ShouldConsider_NormalizedKey()
    {
        var a = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "37", LawSubdivisionType.INCISO, "IV");
        var b = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "37", LawSubdivisionType.INCISO, "iv");
        Assert.Equal(a, b);
        Assert.Equal(a.NormalizedKey, b.NormalizedKey);
    }

    [Fact]
    public void Update_NoChanges_ShouldReturnSameInstance()
    {
        var law = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "37", LawSubdivisionType.PARAGRAFO, "6º");
        var updated = law.Update();
        Assert.Same(law, updated);
    }

    [Fact]
    public void Update_ChangeSubdivisionType_ShouldResetValueIfNotProvided()
    {
        var law = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "37", LawSubdivisionType.PARAGRAFO, "6º");
        var updated = law.Update(subdivisionType: LawSubdivisionType.CAPUT);
        Assert.Equal(LawSubdivisionType.CAPUT, updated.SubdivisionType);
        Assert.Null(updated.SubdivisionValue);
        Assert.Null(updated.NormalizedSubdivisionValue);
        Assert.EndsWith("caput", updated.FullCanonical);
    }

    [Fact]
    public void Update_ChangeMultipleFields()
    {
        var law = Law.Create(LawSource.CONSTITUICAO_FEDERAL, "88", "37", LawSubdivisionType.PARAGRAFO, "6º");
        var updated = law.Update(
            source: LawSource.LEI_ORDINARIA,
            instrumentNumber: "9.784/99",
            article: "2",
            subdivisionType: LawSubdivisionType.INCISO,
            subdivisionValue: "IV");

        Assert.Equal(LawSource.LEI_ORDINARIA, updated.Source);
        Assert.Equal("9.784/99", updated.InstrumentNumber);
        Assert.Equal(2, updated.Article);
        Assert.Equal(LawSubdivisionType.INCISO, updated.SubdivisionType);
        Assert.Equal("IV", updated.SubdivisionValue);
        Assert.Equal("4", updated.NormalizedSubdivisionValue);
        Assert.Contains("Art.2", updated.FullCanonical);
    }

    [Fact]
    public void NormalizedKey_ShouldBeDeterministic()
    {
        var law1 = Law.Create(LawSource.CODIGO_DEFESA_CONSUMIDOR, "8.078/90", "6", LawSubdivisionType.INCISO, "IV");
        var law2 = Law.Create(LawSource.CODIGO_DEFESA_CONSUMIDOR, "8.078/90", "6", LawSubdivisionType.INCISO, "iv");
        Assert.Equal(law1.NormalizedKey, law2.NormalizedKey);
    }
}