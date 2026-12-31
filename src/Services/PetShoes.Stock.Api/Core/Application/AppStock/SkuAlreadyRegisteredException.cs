namespace PetShoes.Stock.Api.Core.Application.AppStock;

public sealed class SkuAlreadyRegisteredException(string sku)
    : Exception($"SKU '{sku}' is already registered.")
{
}
