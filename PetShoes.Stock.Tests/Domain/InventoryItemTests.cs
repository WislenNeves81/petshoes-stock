using PetShoes.Stock.Domain.Entities;
using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Tests.Domain;

public sealed class InventoryItemTests
{
    [Fact]
    public void Create_sets_sku_available_quantity_and_active_state()
    {
        var item = InventoryItem.Create(new Sku("pet-blue-38"), 12);

        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal("PET-BLUE-38", item.Sku.Value);
        Assert.Equal(12, item.AvailableQuantity);
        Assert.True(item.IsActive);
        Assert.Equal(item.CreatedAt, item.UpdatedAt);
    }

    [Fact]
    public void Create_rejects_negative_available_quantity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => InventoryItem.Create(new Sku("PET-001"), -1));
    }

    [Fact]
    public void SetAvailableQuantity_updates_quantity_and_timestamp()
    {
        var item = InventoryItem.Create(new Sku("PET-001"), 10);
        var originalUpdatedAt = item.UpdatedAt;

        item.SetAvailableQuantity(4);

        Assert.Equal(4, item.AvailableQuantity);
        Assert.True(item.UpdatedAt >= originalUpdatedAt);
    }

    [Fact]
    public void SetAvailableQuantity_rejects_negative_quantity_without_changing_state()
    {
        var item = InventoryItem.Create(new Sku("PET-001"), 10);
        var originalUpdatedAt = item.UpdatedAt;

        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetAvailableQuantity(-1));

        Assert.Equal(10, item.AvailableQuantity);
        Assert.Equal(originalUpdatedAt, item.UpdatedAt);
    }

    [Fact]
    public void Deactivate_marks_item_inactive()
    {
        var item = InventoryItem.Create(new Sku("PET-001"), 10);

        item.Deactivate();

        Assert.False(item.IsActive);
    }
}
