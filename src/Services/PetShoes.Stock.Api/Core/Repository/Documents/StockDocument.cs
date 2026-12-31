using Marraia.MongoDb.Core;

namespace PetShoes.Stock.Api.Core.Repository.Documents;

internal sealed class StockDocument : Entity<Guid>
{
    public StockDocument()
    {
    }

    internal StockDocument(
        Guid id,
        string sku,
        int availableQuantity,
        bool isActive,
        DateTime createdAt,
        DateTime updatedAt)
    {
        Id = id;
        Sku = sku;
        AvailableQuantity = availableQuantity;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public string Sku { get; set; } = string.Empty;
    public int AvailableQuantity { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
