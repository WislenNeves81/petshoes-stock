using Marraia.MongoDb.Repositories;
using Marraia.MongoDb.Repositories.Interfaces;
using MongoDB.Driver;
using PetShoes.Stock.Api.Core.Repository.Documents;
using PetShoes.Stock.Domain.Entities;
using PetShoes.Stock.Domain.Repositories;
using PetShoes.Stock.Domain.ValueObjects;

namespace PetShoes.Stock.Api.Core.Repository;

internal sealed class StockRepository : MongoDbRepositoryStandard<StockDocument, Guid>, IStockRepository
{
    public StockRepository(IMongoContext context) : base(context)
    {
    }

    public async Task InsertAsync(InventoryItem item)
    {
        await Collection.InsertOneAsync(ToDocument(item)).ConfigureAwait(false);
    }

    public async Task<InventoryItem?> GetByIdAsync(Guid id)
    {
        var document = await Collection.Find(item => item.Id == id)
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);

        return document is null ? null : ToDomain(document);
    }

    public async Task<InventoryItem?> GetBySkuAsync(Sku sku)
    {
        var document = await Collection.Find(item => item.Sku == sku.Value)
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);

        return document is null ? null : ToDomain(document);
    }

    public async Task<bool> UpdateAsync(InventoryItem item)
    {
        var result = await Collection.ReplaceOneAsync(
                document => document.Id == item.Id,
                ToDocument(item),
                new ReplaceOptions { IsUpsert = false })
            .ConfigureAwait(false);

        return result.MatchedCount > 0;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var result = await Collection.UpdateOneAsync(
                document => document.Id == id,
                Builders<StockDocument>.Update
                    .Set(document => document.IsActive, false)
                    .Set(document => document.UpdatedAt, DateTime.UtcNow))
            .ConfigureAwait(false);

        return result.MatchedCount > 0;
    }

    private static StockDocument ToDocument(InventoryItem item)
    {
        return new StockDocument(
            item.Id,
            item.Sku.Value,
            item.AvailableQuantity,
            item.IsActive,
            item.CreatedAt.UtcDateTime,
            item.UpdatedAt.UtcDateTime);
    }

    private static InventoryItem ToDomain(StockDocument document)
    {
        return InventoryItem.Rehydrate(
            document.Id,
            new Sku(document.Sku),
            document.AvailableQuantity,
            document.IsActive,
            new DateTimeOffset(DateTime.SpecifyKind(document.CreatedAt, DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(document.UpdatedAt, DateTimeKind.Utc)));
    }
}
