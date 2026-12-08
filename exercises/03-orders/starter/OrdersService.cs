using Dapper;
using Microsoft.Data.SqlClient;

namespace Orders.Api;

/// <summary>Reglas y acceso a datos de pedidos. Aquí el SQL se escribe a mano, siempre con parámetros.</summary>
public class OrdersService(SqlConnection db)
{
    public async Task<List<CustomerDto>> GetCustomersAsync()
    {
        // Ejemplo resuelto
        return (await db.QueryAsync<CustomerDto>("SELECT Id, Name, Email FROM Customers ORDER BY Name")).AsList();
    }

    public async Task<List<ProductDto>> GetProductsAsync()
    {
        // TODO 1: lista los productos por nombre
        throw new NotImplementedException("TODO 1");
    }

    public async Task<List<OrderSummaryDto>> GetOrdersAsync(string? status)
    {
        // TODO 2: lista los pedidos con el nombre del cliente (JOIN), el más reciente primero; filtra por estado
        throw new NotImplementedException("TODO 2");
    }

    public async Task<OrderDto> GetByIdAsync(int id)
    {
        // TODO 3: trae el pedido y sus renglones; si no existe, 404
        throw new NotImplementedException("TODO 3");
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request)
    {
        // TODO 4: en una transacción descuenta stock y guarda pedido y renglones; si algo falla, no queda nada
        throw new NotImplementedException("TODO 4");
    }

    public async Task<OrderDto> CancelAsync(int id)
    {
        // TODO 5: en una transacción marca CANCELLED y regresa el stock; si ya estaba cancelado, 409
        throw new NotImplementedException("TODO 5");
    }

    private static ApiException NotFound(int id) => new(404, $"No existe el pedido {id}.");
}
