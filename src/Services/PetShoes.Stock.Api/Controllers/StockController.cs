using Microsoft.AspNetCore.Mvc;
using PetShoes.Stock.Api.Core.Application.AppStock;
using PetShoes.Stock.Api.Core.Application.AppStock.Input;
using PetShoes.Stock.Api.Core.Application.AppStock.Interface;

namespace PetShoes.Stock.Api.Controllers;

[Route("petshoes/api/[controller]")]
[ApiController]
public sealed class StockController(IStockAppService stockAppService) : ControllerBase
{
    [HttpGet("{itemStockId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsync(Guid itemStockId)
    {
        var item = await stockAppService.GetStockByIdAsync(itemStockId).ConfigureAwait(false);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> PostAsync([FromBody] StockInput input)
    {
        try
        {
            var item = await stockAppService.InsertAsync(input).ConfigureAwait(false);
            return CreatedAtAction(nameof(GetAsync), new { itemStockId = item.Id }, item);
        }
        catch (SkuAlreadyRegisteredException exception)
        {
            return Conflict(new ProblemDetails
            {
                Title = "SKU already registered",
                Detail = exception.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }

    [HttpPut("{itemStockId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutAsync(
        Guid itemStockId,
        [FromBody] AvailableQuantityInput input)
    {
        var item = await stockAppService.UpdateAsync(itemStockId, input).ConfigureAwait(false);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpDelete("{itemStockId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(Guid itemStockId)
    {
        var deactivated = await stockAppService.DeleteAsync(itemStockId).ConfigureAwait(false);
        return deactivated ? NoContent() : NotFound();
    }
}
