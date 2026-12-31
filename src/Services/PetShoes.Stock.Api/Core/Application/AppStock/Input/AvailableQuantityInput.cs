using System.ComponentModel.DataAnnotations;

namespace PetShoes.Stock.Api.Core.Application.AppStock.Input;

public sealed class AvailableQuantityInput
{
    [Range(0, int.MaxValue)]
    public int AvailableQuantity { get; init; }
}
