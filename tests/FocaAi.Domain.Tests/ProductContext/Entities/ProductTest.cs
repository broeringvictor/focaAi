using FocaAi.Domain.ProductContext.Entities;
using FocaAi.Domain.SharedContext.ValueObjects;

namespace FocaAi.Domain.Tests.ProductContext.Entities;

public class ProductTest
{
    private static Product NewProduct()
        => Product.Create(
            title: "Notebook Gamer",
            description: "RTX 4060",
            note: "Linha 2025",
            slugRaw: "Notebook Gamer RTX 4060",
            priceAmount: 7599.999m); // normaliza p/ 7600.00

    [Fact]
    public void ShouldCreate_Product_WithNormalizedValues()
    {
        var product = NewProduct();

        Assert.Equal("Notebook Gamer", product.Description.Title);
        Assert.Equal("notebook-gamer-rtx-4060", product.Slug.Value);
        Assert.Equal(7600.00m, product.Amount.Value);
        Assert.False(product.Tracker.IsSoftDeleted());
        Assert.True(product.Tracker.CreatedAtUtc <= product.Tracker.UpdatedAtUtc);
    }

    [Fact]
    public void ShouldEdit_ShouldChange_AllCoreValues_And_UpdateTracker()
    {
        var product = NewProduct();
        var beforeUpdate = product.Tracker.UpdatedAtUtc;

        product.Edit(
            title: "Mouse Sem Fio",
            description: "RGB 16000 DPI",
            note: "Nova geração",
            slugRaw: "Mouse Sem Fio RGB",
            priceAmount: 199.457m);

        Assert.Equal("Mouse Sem Fio", product.Description.Title);
        Assert.Equal("mouse-sem-fio-rgb", product.Slug.Value);
        Assert.Equal(199.46m, product.Amount.Value);
        Assert.True(product.Tracker.UpdatedAtUtc > beforeUpdate);
    }

    [Fact]
    public void ShouldUpdateDescription_ShouldModify_OnlyDescription_AndTouchTracker()
    {
        var product = NewProduct();
        var before = product.Tracker.UpdatedAtUtc;

        product.UpdateDescription("Novo Título", "Nova Desc", "Nova Nota");

        Assert.Equal("Novo Título", product.Description.Title);
        Assert.True(product.Tracker.UpdatedAtUtc > before);
    }

    [Fact]
    public void ShouldUpdateSlug_ShouldModify_OnlySlug()
    {
        var product = NewProduct();
        var before = product.Tracker.UpdatedAtUtc;

        product.UpdateSlug("Outro Slug de Produto 2025");

        Assert.Equal("outro-slug-de-produto-2025", product.Slug.Value);
        Assert.True(product.Tracker.UpdatedAtUtc > before);
    }

    [Fact]
    public void ShouldUpdatePrice_ShouldModify_OnlyPrice()
    {
        var product = NewProduct();
        var before = product.Tracker.UpdatedAtUtc;

        product.UpdatePrice(99.999m);

        Assert.Equal(100.00m, product.Amount.Value);
        Assert.True(product.Tracker.UpdatedAtUtc > before);
    }

    [Fact]
    public void ShouldIncreasePrice_ShouldAddValue()
    {
        var product = NewProduct();
        product.IncreasePrice(50.256m);
        Assert.Equal(7650.26m, product.Amount.Value);
    }

    [Fact]
    public void ShouldDecreasePrice_ShouldSubtractValue()
    {
        var product = NewProduct();
        product.DecreasePrice(600.40m);
        Assert.Equal(6999.60m, product.Amount.Value);
    }

    [Fact]
    public void ShouldDecreasePrice_ShouldThrow_IfNegativeDelta()
    {
        var product = NewProduct();
        Assert.Throws<ArgumentException>(() => product.DecreasePrice(-5m));
    }

    [Fact]
    public void ShouldIncreasePrice_ShouldThrow_IfNegativeDelta()
    {
        var product = NewProduct();
        Assert.Throws<ArgumentException>(() => product.IncreasePrice(-1m));
    }

    [Fact]
    public void ShouldApplyPercentageDiscount_ShouldReducePrice()
    {
        var product = NewProduct();
        product.ApplyPercentageDiscount(10m); // 7600 => 760.00 discount => 6840.00
        Assert.Equal(6840.00m, product.Amount.Value);
    }

    [Fact]
    public void ShouldApplyPercentageDiscount_ZeroPercent_ShouldNotChange()
    {
        var product = NewProduct();
        var before = product.Amount.Value;
        product.ApplyPercentageDiscount(0m);
        Assert.Equal(before, product.Amount.Value);
    }

    [Fact]
    public void ShouldApplyPercentageDiscount_GreaterOrEqual_ThanPrice_ShouldZero()
    {
        var product = Product.Create("Item", "Desc", null, "Item slug", 10m);
        product.ApplyPercentageDiscount(100m);
        Assert.Equal(0m, product.Amount.Value);
    }

    [Fact]
    public void ShouldApplyPercentageDiscount_ShouldThrow_WhenNegative()
    {
        var product = NewProduct();
        Assert.Throws<ArgumentException>(() => product.ApplyPercentageDiscount(-1m));
    }

    [Fact]
    public void ShouldDelete_ShouldUseTrackerSoftDelete()
    {
        var product = NewProduct();
        Assert.False(product.Tracker.IsSoftDeleted());
        product.Delete();
        Assert.True(product.Tracker.IsSoftDeleted());
    }

    [Fact]
    public void ShouldDelete_ShouldBeIdempotent()
    {
        var product = NewProduct();
        product.Delete();
        var deletedAt = product.Tracker.DeletedAtUtc;
        product.Delete();
        Assert.Equal(deletedAt, product.Tracker.DeletedAtUtc);
    }

    [Fact]
    public void ShouldAfterDelete_Modifications_ShouldThrow()
    {
        var product = NewProduct();
        product.Delete();
        Assert.Throws<InvalidOperationException>(() => product.UpdatePrice(50m));
        Assert.Throws<InvalidOperationException>(() => product.UpdateSlug("novo slug"));
        Assert.Throws<InvalidOperationException>(() => product.UpdateDescription("A", null, null));
        Assert.Throws<InvalidOperationException>(() => product.Edit("x", null, null, "y", 10m));
        Assert.Throws<InvalidOperationException>(() => product.ApplyPercentageDiscount(5m));
    }

    [Fact]
    public void ShouldMultipleSequentialOperations_ShouldAlwaysAdvanceUpdatedAt()
    {
        var product = NewProduct();
        var t1 = product.Tracker.UpdatedAtUtc;
        product.UpdatePrice(500m);
        var t2 = product.Tracker.UpdatedAtUtc;
        product.UpdateSlug("slug 1");
        var t3 = product.Tracker.UpdatedAtUtc;
        product.IncreasePrice(5m);
        var t4 = product.Tracker.UpdatedAtUtc;

        Assert.True(t2 > t1);
        Assert.True(t3 > t2);
        Assert.True(t4 > t3);
    }
}