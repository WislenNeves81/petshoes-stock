using PetShoes.Stock.Api.Core.Application.AppStock.ViewModel;
using PetShoes.Stock.Domain.Entities;

namespace PetShoes.Stock.Api.Core.Application.AppStock.Mapping;

internal static class StockMapping
{
    internal static StockViewModel ToViewModel(this InventoryItem item)
    {
        return new StockViewModel
        {
            Id = item.Id,
            Sku = item.Sku.Value,
            AvailableQuantity = item.AvailableQuantity,
            IsActive = item.IsActive,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }
}
