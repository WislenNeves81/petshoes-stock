namespace PetShoes.Stock.Api.Core.Application.AppStock.ViewModel;

public sealed class StockViewModel
{
    public Guid Id { get; init; }
    public string Sku { get; init; } = string.Empty;
    public int AvailableQuantity { get; init; }
    public bool IsActive { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}
