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
        // TODO 1: responde 200 con los productos
        throw new NotImplementedException("TODO 1");
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderSummaryDto>>> GetOrders(
        [RegularExpression("^(CONFIRMED|CANCELLED)$", ErrorMessage = "El estado debe ser CONFIRMED o CANCELLED.")] string? status)
    {
        // TODO 2: responde 200 con los pedidos
        throw new NotImplementedException("TODO 2");
    }

    [HttpGet("orders/{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        // TODO 3: responde 200 con el pedido
        throw new NotImplementedException("TODO 3");
    }

    [HttpPost("orders")]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request)
    {
        // TODO 4: responde 201 con el pedido y la cabecera Location
        throw new NotImplementedException("TODO 4");
    }

    [HttpPost("orders/{id:int}/cancel")]
    public async Task<ActionResult<OrderDto>> Cancel(int id)
    {
        // TODO 5: responde 200 con el pedido cancelado
        throw new NotImplementedException("TODO 5");
    }
}
