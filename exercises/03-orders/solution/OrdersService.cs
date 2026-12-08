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
        return (await db.QueryAsync<ProductDto>("SELECT Id, Name, Price, Stock FROM Products ORDER BY Name")).AsList();
    }

    public async Task<List<OrderSummaryDto>> GetOrdersAsync(string? status)
    {
        return (await db.QueryAsync<OrderSummaryDto>("""
            SELECT o.Id, o.CustomerId, c.Name AS CustomerName, o.Status, o.Total, o.CreatedAt
            FROM Orders o
            JOIN Customers c ON c.Id = o.CustomerId
            WHERE @status IS NULL OR o.Status = @status
            ORDER BY o.Id DESC
            """, new { status })).AsList();
    }

    public async Task<OrderDto> GetByIdAsync(int id)
    {
        var order = await db.QuerySingleOrDefaultAsync<OrderDto>("""
            SELECT o.Id, o.CustomerId, c.Name AS CustomerName, o.Status, o.Total, o.CreatedAt
            FROM Orders o
            JOIN Customers c ON c.Id = o.CustomerId
            WHERE o.Id = @id
            """, new { id }) ?? throw NotFound(id);

        order.Items = (await db.QueryAsync<OrderItemDto>("""
            SELECT i.ProductId, p.Name AS ProductName, i.Quantity, i.UnitPrice, i.Quantity * i.UnitPrice AS Subtotal
            FROM OrderItems i
            JOIN Products p ON p.Id = i.ProductId
            WHERE i.OrderId = @id
            ORDER BY p.Name
            """, new { id })).AsList();
        return order;
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request)
    {
        await db.OpenAsync();
        int orderId;
        await using (var transaction = (SqlTransaction)await db.BeginTransactionAsync())
        {
            var customerExists = await db.ExecuteScalarAsync<bool>(
                "SELECT CAST(COUNT(*) AS BIT) FROM Customers WHERE Id = @CustomerId", request, transaction);
            if (!customerExists)
                throw new ApiException(400, "El cliente no existe.");

            orderId = await db.ExecuteScalarAsync<int>("""
                INSERT Orders (CustomerId, Status, Total) OUTPUT INSERTED.Id
                VALUES (@CustomerId, 'CONFIRMED', 0)
                """, request, transaction);

            // Siempre en el mismo orden, para que dos pedidos a la vez no se bloqueen entre sí (deadlock)
            foreach (var item in request.Items.OrderBy(i => i.ProductId))
            {
                // Revisa y descuenta en una sola instrucción: así no se vende dos veces la última pieza
                var price = await db.ExecuteScalarAsync<decimal?>("""
                    UPDATE Products SET Stock = Stock - @Quantity
                    OUTPUT INSERTED.Price
                    WHERE Id = @ProductId AND Stock >= @Quantity
                    """, item, transaction);

                if (price is null)
                {
                    var name = await db.ExecuteScalarAsync<string?>(
                        "SELECT Name FROM Products WHERE Id = @ProductId", item, transaction);
                    throw name is null
                        ? new ApiException(400, $"El producto {item.ProductId} no existe.")
                        : new ApiException(409, $"No hay stock suficiente de {name}.");
                }

                await db.ExecuteAsync("""
                    INSERT OrderItems (OrderId, ProductId, Quantity, UnitPrice)
                    VALUES (@orderId, @ProductId, @Quantity, @price)
                    """, new { orderId, item.ProductId, item.Quantity, price }, transaction);
            }

            await db.ExecuteAsync("""
                UPDATE Orders SET Total = (SELECT SUM(Quantity * UnitPrice) FROM OrderItems WHERE OrderId = @orderId)
                WHERE Id = @orderId
                """, new { orderId }, transaction);

            await transaction.CommitAsync();
        } // Sin Commit, al salir se hace Rollback

        return await GetByIdAsync(orderId);
    }

    public async Task<OrderDto> CancelAsync(int id)
    {
        await db.OpenAsync();
        await using (var transaction = (SqlTransaction)await db.BeginTransactionAsync())
        {
            var updated = await db.ExecuteAsync(
                "UPDATE Orders SET Status = 'CANCELLED' WHERE Id = @id AND Status = 'CONFIRMED'", new { id }, transaction);

            if (updated == 0)
            {
                var exists = await db.ExecuteScalarAsync<bool>(
                    "SELECT CAST(COUNT(*) AS BIT) FROM Orders WHERE Id = @id", new { id }, transaction);
                throw exists ? new ApiException(409, "El pedido ya estaba cancelado.") : NotFound(id);
            }

            var items = await db.QueryAsync<CreateOrderItem>(
                "SELECT ProductId, Quantity FROM OrderItems WHERE OrderId = @id ORDER BY ProductId", new { id }, transaction);
            foreach (var item in items)
                await db.ExecuteAsync("UPDATE Products SET Stock = Stock + @Quantity WHERE Id = @ProductId", item, transaction);

            await transaction.CommitAsync();
        }
        return await GetByIdAsync(id);
    }

    private static ApiException NotFound(int id) => new(404, $"No existe el pedido {id}.");
}
