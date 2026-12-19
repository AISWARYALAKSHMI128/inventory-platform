using Inventory.Domain.Entities;
using Inventory.Domain.Exceptions;
using Xunit;

namespace Inventory.UnitTests;

public class StockLevelTests
{
    private static StockLevel LevelWith(int quantity)
    {
        var level = new StockLevel();
        level.Apply(quantity);
        return level;
    }

    [Theory]
    [InlineData(10, 5, 15)]
    [InlineData(10, -4, 6)]
    [InlineData(0, 3, 3)]
    [InlineData(7, -7, 0)]
    public void Apply_ValidChange_UpdatesQuantity(int start, int change, int expected)
    {
        var level = LevelWith(start);

        level.Apply(change);

        Assert.Equal(expected, level.QuantityOnHand);
    }

    [Fact]
    public void Apply_MoreThanAvailable_ThrowsInsufficientStock()
    {
        var level = LevelWith(5);

        var ex = Assert.Throws<InsufficientStockException>(() => level.Apply(-6));

        Assert.Equal(5, ex.Available);
        Assert.Equal(6, ex.Requested);
    }

    [Fact]
    public void Apply_WhenInsufficient_LeavesQuantityUnchanged()
    {
        var level = LevelWith(5);

        Assert.Throws<InsufficientStockException>(() => level.Apply(-10));

        Assert.Equal(5, level.QuantityOnHand);
    }
}
