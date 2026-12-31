using PetShoes.Stock.Api.Core.Application.AppStock.Input;
using PetShoes.Stock.Api.Core.Application.AppStock.Interface;
using PetShoes.Stock.Api.Core.Application.AppStock.Mapping;
using PetShoes.Stock.Api.Core.Application.AppStock.ViewModel;
using PetShoes.Stock.Domain.Entities;
using PetShoes.Stock.Domain.Repositories;
using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Api.Core.Application.AppStock;

public sealed class StockAppService(IStockRepository stockRepository) : IStockAppService
{
    public async Task<StockViewModel> InsertAsync(StockInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var sku = new Sku(input.Sku);
        if (await stockRepository.GetBySkuAsync(sku).ConfigureAwait(false) is not null)
        {
            throw new SkuAlreadyRegisteredException(sku.Value);
        }

        var item = InventoryItem.Create(sku, input.AvailableQuantity);
        await stockRepository.InsertAsync(item).ConfigureAwait(false);
        return item.ToViewModel();
    }

    public async Task<StockViewModel?> GetStockByIdAsync(Guid id)
    {
        var item = await stockRepository.GetByIdAsync(id).ConfigureAwait(false);
        return item?.ToViewModel();
    }

    public async Task<StockViewModel?> UpdateAsync(Guid id, AvailableQuantityInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var item = await stockRepository.GetByIdAsync(id).ConfigureAwait(false);
        if (item is null)
        {
            return null;
        }

        item.SetAvailableQuantity(input.AvailableQuantity);
        var updated = await stockRepository.UpdateAsync(item).ConfigureAwait(false);
        return updated ? item.ToViewModel() : null;
    }

    public Task<bool> DeleteAsync(Guid id) => stockRepository.DeactivateAsync(id);
}
