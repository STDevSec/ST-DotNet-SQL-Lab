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
        // TODO 1: responde 200 con la página de productos
        throw new NotImplementedException("TODO 1");
    }

    [HttpGet("products/{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        // TODO 2: responde 200 con el producto
        throw new NotImplementedException("TODO 2");
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductDto>> Create(SaveProductRequest request)
    {
        // TODO 3: responde 201 con el producto y la cabecera Location
        throw new NotImplementedException("TODO 3");
    }

    [HttpPut("products/{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, SaveProductRequest request)
    {
        // TODO 4: responde 200 con el producto actualizado
        throw new NotImplementedException("TODO 4");
    }

    [HttpDelete("products/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // TODO 5: responde 204 sin contenido
        throw new NotImplementedException("TODO 5");
    }

    [HttpGet("products/{id:int}/movements")]
    public async Task<ActionResult<List<MovementDto>>> GetMovements(int id)
    {
        // TODO 6: responde 200 con los movimientos
        throw new NotImplementedException("TODO 6");
    }

    [HttpPost("products/{id:int}/movements")]
    public async Task<ActionResult<MovementResult>> AddMovement(int id, CreateMovementRequest request)
    {
        // TODO 7: responde 201 con el movimiento y el stock nuevo
        throw new NotImplementedException("TODO 7");
    }
}
