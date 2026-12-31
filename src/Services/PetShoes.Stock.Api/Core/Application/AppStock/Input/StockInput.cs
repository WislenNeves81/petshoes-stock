using System.ComponentModel.DataAnnotations;

namespace PetShoes.Stock.Api.Core.Application.AppStock.Input;

public sealed class StockInput
{
    [Required]
    [StringLength(64, MinimumLength = 1)]
    [RegularExpression("^[A-Za-z0-9-]+$")]
    public string Sku { get; init; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int AvailableQuantity { get; init; }
}
