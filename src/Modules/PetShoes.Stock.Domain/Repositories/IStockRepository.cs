using PetShoes.Stock.Domain.Entities;
using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Domain.Repositories;

public interface IStockRepository
{
    Task InsertAsync(InventoryItem item);
    Task<InventoryItem?> GetByIdAsync(Guid id);
    Task<InventoryItem?> GetBySkuAsync(Sku sku);
    Task<bool> UpdateAsync(InventoryItem item);
    Task<bool> DeactivateAsync(Guid id);
}
