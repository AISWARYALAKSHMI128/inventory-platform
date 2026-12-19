using Inventory.Application.Common;
using Inventory.Application.Products;
using Inventory.Domain.Entities;
using Inventory.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Inventory.UnitTests;

public class ProductServiceTests
{
    private static ProductService CreateService()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new InventoryDbContext(options);
        db.Categories.Add(new Category { Id = 1, Name = "Brakes" });
        db.SaveChanges();

        return new ProductService(db);
    }

    private static CreateProductRequest NewRequest(string sku = "BRK-0001", int categoryId = 1) =>
        new(sku, "Test Brake Pad", null, categoryId, 10m, 20m, 5, 10);

    [Fact]
    public async Task Create_ValidRequest_UppercasesSkuAndIsActive()
    {
        var service = CreateService();

        var created = await service.CreateAsync(NewRequest("brk-0001"), CancellationToken.None);

        Assert.Equal("BRK-0001", created.Sku);
        Assert.Equal("Brakes", created.CategoryName);
        Assert.True(created.IsActive);
    }

    [Fact]
    public async Task Create_DuplicateSku_ThrowsConflict()
    {
        var service = CreateService();
        await service.CreateAsync(NewRequest("BRK-0001"), CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(
            () => service.CreateAsync(NewRequest("brk-0001"), CancellationToken.None));
    }

    [Fact]
    public async Task Create_UnknownCategory_ThrowsBadRequest()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BadRequestException>(
            () => service.CreateAsync(NewRequest(categoryId: 999), CancellationToken.None));
    }

    [Fact]
    public async Task Update_MissingProduct_ThrowsNotFound()
    {
        var service = CreateService();
        var request = new UpdateProductRequest("X", null, 1, 1m, 2m, 1, 1, true);

        await Assert.ThrowsAsync<NotFoundException>(
            () => service.UpdateAsync(12345, request, CancellationToken.None));
    }

    [Fact]
    public async Task Deactivate_ExistingProduct_SetsInactiveButKeepsRow()
    {
        var service = CreateService();
        var created = await service.CreateAsync(NewRequest(), CancellationToken.None);

        await service.DeactivateAsync(created.Id, CancellationToken.None);

        var found = await service.GetByIdAsync(created.Id, CancellationToken.None);
        Assert.NotNull(found);
        Assert.False(found!.IsActive);
    }

    [Fact]
    public async Task GetPaged_HidesInactiveByDefault_AndShowsThemWhenAsked()
    {
        var service = CreateService();
        var first = await service.CreateAsync(NewRequest("BRK-0001"), CancellationToken.None);
        await service.CreateAsync(NewRequest("BRK-0002"), CancellationToken.None);
        await service.DeactivateAsync(first.Id, CancellationToken.None);

        var activeOnly = await service.GetPagedAsync(null, null, false, 1, 20, CancellationToken.None);
        var all = await service.GetPagedAsync(null, null, true, 1, 20, CancellationToken.None);

        Assert.Equal(1, activeOnly.TotalCount);
        Assert.Equal(2, all.TotalCount);
    }

    [Fact]
    public async Task GetPaged_PageSizeAboveLimit_IsCappedAt100()
    {
        var service = CreateService();

        var result = await service.GetPagedAsync(null, null, false, 1, 5000, CancellationToken.None);

        Assert.Equal(100, result.PageSize);
    }
}
