using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Domain.Entities;

public sealed class InventoryItem
{
    public Guid Id { get; }
    public Sku Sku { get; }
    public int AvailableQuantity { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }

    private InventoryItem(
        Guid id,
        Sku sku,
        int availableQuantity,
        bool isActive,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Inventory item id cannot be empty.", nameof(id));
        }

        ArgumentNullException.ThrowIfNull(sku);
        ValidateQuantity(availableQuantity);

        Id = id;
        Sku = sku;
        AvailableQuantity = availableQuantity;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static InventoryItem Create(Sku sku, int availableQuantity)
    {
        var now = DateTimeOffset.UtcNow;
        return new InventoryItem(Guid.NewGuid(), sku, availableQuantity, true, now, now);
    }

    public static InventoryItem Rehydrate(
        Guid id,
        Sku sku,
        int availableQuantity,
        bool isActive,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        return new InventoryItem(id, sku, availableQuantity, isActive, createdAt, updatedAt);
    }

    public void SetAvailableQuantity(int quantity)
    {
        ValidateQuantity(quantity);
        AvailableQuantity = quantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Available quantity cannot be negative.");
        }
    }
}
