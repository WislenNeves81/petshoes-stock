using NSubstitute;
using PetShoes.Stock.Api.Core.Application.AppStock;
using PetShoes.Stock.Api.Core.Application.AppStock.Input;
using PetShoes.Stock.Domain.Entities;
using PetShoes.Stock.Domain.Repositories;
using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Tests.Services;

public sealed class StockAppServiceTests
{
    private readonly IStockRepository _stockRepository = Substitute.For<IStockRepository>();
    private readonly StockAppService _service;

    public StockAppServiceTests()
    {
        _service = new StockAppService(_stockRepository);
    }

    [Fact]
    public async Task InsertAsync_persists_new_sku()
    {
        _stockRepository.GetBySkuAsync(Arg.Any<Sku>()).Returns((InventoryItem?)null);
        var input = new StockInput { Sku = "pet-blue-38", AvailableQuantity = 8 };

        var result = await _service.InsertAsync(input);

        Assert.Equal("PET-BLUE-38", result.Sku);
        Assert.Equal(8, result.AvailableQuantity);
        await _stockRepository.Received(1).InsertAsync(Arg.Is<InventoryItem>(item =>
            item.Sku.Value == "PET-BLUE-38" && item.AvailableQuantity == 8));
    }

    [Fact]
    public async Task InsertAsync_rejects_duplicate_sku()
    {
        var existing = InventoryItem.Create(new Sku("PET-001"), 3);
        _stockRepository.GetBySkuAsync(existing.Sku).Returns(existing);

        await Assert.ThrowsAsync<SkuAlreadyRegisteredException>(() =>
            _service.InsertAsync(new StockInput { Sku = "pet-001", AvailableQuantity = 5 }));

        await _stockRepository.DidNotReceive().InsertAsync(Arg.Any<InventoryItem>());
    }

    [Fact]
    public async Task UpdateAsync_returns_null_when_item_does_not_exist()
    {
        _stockRepository.GetByIdAsync(Arg.Any<Guid>()).Returns((InventoryItem?)null);

        var result = await _service.UpdateAsync(Guid.NewGuid(), new AvailableQuantityInput
        {
            AvailableQuantity = 4
        });

        Assert.Null(result);
        await _stockRepository.DidNotReceive().UpdateAsync(Arg.Any<InventoryItem>());
    }

    [Fact]
    public async Task UpdateAsync_sets_available_quantity()
    {
        var item = InventoryItem.Create(new Sku("PET-001"), 10);
        _stockRepository.GetByIdAsync(item.Id).Returns(item);
        _stockRepository.UpdateAsync(item).Returns(true);

        var result = await _service.UpdateAsync(item.Id, new AvailableQuantityInput
        {
            AvailableQuantity = 4
        });

        Assert.NotNull(result);
        Assert.Equal(4, result.AvailableQuantity);
        await _stockRepository.Received(1).UpdateAsync(item);
    }
}
