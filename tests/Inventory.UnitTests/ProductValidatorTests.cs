using FluentValidation.TestHelper;
using Inventory.Application.Products;
using Xunit;

namespace Inventory.UnitTests;

public class ProductValidatorTests
{
    private readonly CreateProductRequestValidator _create = new();
    private readonly UpdateProductRequestValidator _update = new();

    private static CreateProductRequest ValidCreate() =>
        new("BRK-0001", "Brake Pad", null, 1, 10m, 20m, 5, 10);

    private static UpdateProductRequest ValidUpdate() =>
        new("Brake Pad", null, 1, 10m, 20m, 5, 10, true);

    [Fact]
    public void Create_ValidRequest_HasNoErrors()
    {
        var result = _create.TestValidate(ValidCreate());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("bad sku!")]
    [InlineData("under_score")]
    public void Create_InvalidSku_Fails(string sku)
    {
        var result = _create.TestValidate(ValidCreate() with { Sku = sku });
        result.ShouldHaveValidationErrorFor(x => x.Sku);
    }

    [Fact]
    public void Create_SkuLongerThan50_Fails()
    {
        var result = _create.TestValidate(ValidCreate() with { Sku = new string('A', 51) });
        result.ShouldHaveValidationErrorFor(x => x.Sku);
    }

    [Fact]
    public void Create_EmptyName_Fails()
    {
        var result = _create.TestValidate(ValidCreate() with { Name = "" });
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Create_NegativeCost_Fails()
    {
        var result = _create.TestValidate(ValidCreate() with { UnitCost = -1m });
        result.ShouldHaveValidationErrorFor(x => x.UnitCost);
    }

    [Fact]
    public void Create_PriceWithThreeDecimals_Fails()
    {
        var result = _create.TestValidate(ValidCreate() with { UnitPrice = 7.999m });
        result.ShouldHaveValidationErrorFor(x => x.UnitPrice);
    }

    [Fact]
    public void Create_ZeroReorderQuantity_Fails()
    {
        var result = _create.TestValidate(ValidCreate() with { ReorderQuantity = 0 });
        result.ShouldHaveValidationErrorFor(x => x.ReorderQuantity);
    }

    [Fact]
    public void Update_ValidRequest_HasNoErrors()
    {
        var result = _update.TestValidate(ValidUpdate());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Update_EmptyName_Fails()
    {
        var result = _update.TestValidate(ValidUpdate() with { Name = "" });
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
