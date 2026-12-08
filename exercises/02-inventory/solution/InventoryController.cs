using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api;

[ApiController]
[Route("api")]
public class InventoryController(InventoryService service) : ControllerBase
{
    // Ejemplo resuelto: GET /api/categories
    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
        => Ok(await service.GetCategoriesAsync());

    [HttpGet("products")]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts([FromQuery] ProductQuery filter)
    {
        return Ok(await service.GetProductsAsync(filter));
    }

    [HttpGet("products/{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        return Ok(await service.GetByIdAsync(id));
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductDto>> Create(SaveProductRequest request)
    {
        var product = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("products/{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, SaveProductRequest request)
    {
        return Ok(await service.UpdateAsync(id, request));
    }

    [HttpDelete("products/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("products/{id:int}/movements")]
    public async Task<ActionResult<List<MovementDto>>> GetMovements(int id)
    {
        return Ok(await service.GetMovementsAsync(id));
    }

    [HttpPost("products/{id:int}/movements")]
    public async Task<ActionResult<MovementResult>> AddMovement(int id, CreateMovementRequest request)
    {
        var result = await service.AddMovementAsync(id, request);
        return CreatedAtAction(nameof(GetMovements), new { id }, result);
    }
}
