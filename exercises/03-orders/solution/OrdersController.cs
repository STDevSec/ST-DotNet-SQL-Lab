using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Orders.Api;

[ApiController]
[Route("api")]
public class OrdersController(OrdersService service) : ControllerBase
{
    // Ejemplo resuelto: GET /api/customers
    [HttpGet("customers")]
    public async Task<ActionResult<List<CustomerDto>>> GetCustomers()
        => Ok(await service.GetCustomersAsync());

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductDto>>> GetProducts()
    {
        return Ok(await service.GetProductsAsync());
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderSummaryDto>>> GetOrders(
        [RegularExpression("^(CONFIRMED|CANCELLED)$", ErrorMessage = "El estado debe ser CONFIRMED o CANCELLED.")] string? status)
    {
        return Ok(await service.GetOrdersAsync(status));
    }

    [HttpGet("orders/{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        return Ok(await service.GetByIdAsync(id));
    }

    [HttpPost("orders")]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request)
    {
        var order = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPost("orders/{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id)
    {
        return Ok(await service.CancelAsync(id));
    }
}
