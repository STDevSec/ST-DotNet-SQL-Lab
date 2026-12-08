using System.ComponentModel.DataAnnotations;

namespace Orders.Api;

// Dapper llena estas clases con las columnas que tienen el mismo nombre
public record CustomerDto(int Id, string Name, string Email);
public record ProductDto(int Id, string Name, decimal Price, int Stock);
public record OrderItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Subtotal);

public class OrderSummaryDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderDto : OrderSummaryDto
{
    public List<OrderItemDto> Items { get; set; } = [];
}

public class CreateOrderRequest : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Elige un cliente.")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Agrega al menos un producto.")]
    [MinLength(1, ErrorMessage = "Agrega al menos un producto.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 productos por pedido.")]
    public List<CreateOrderItem> Items { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Items.DistinctBy(i => i.ProductId).Count() != Items.Count)
            yield return new ValidationResult("No repitas productos: suma las cantidades.", [nameof(Items)]);
    }
}

public class CreateOrderItem
{
    [Range(1, int.MaxValue, ErrorMessage = "Elige un producto.")]
    public int ProductId { get; set; }

    [Range(1, 1000, ErrorMessage = "La cantidad va de 1 a 1,000.")]
    public int Quantity { get; set; }
}
