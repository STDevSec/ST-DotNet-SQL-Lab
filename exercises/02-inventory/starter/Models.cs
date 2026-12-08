using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Api;

// Modelos: representan las tablas de SQL Server
public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Column(TypeName = "decimal(12,2)")]
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int MinStock { get; set; }
}

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    [Column(TypeName = "varchar(3)")]
    public required string Type { get; set; }
    public int Quantity { get; set; }
    public required string Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

// DTOs: lo que viaja por HTTP
public record CategoryDto(int Id, string Name);

public record ProductDto(int Id, string Sku, string Name, int CategoryId, string CategoryName,
    decimal Price, int Stock, int MinStock, bool IsLowStock);

public record MovementDto(int Id, int ProductId, string Type, int Quantity, string Reason, DateTime CreatedAt);

public record MovementResult(MovementDto Movement, int NewStock);

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}

public class ProductQuery
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public bool LowStock { get; set; }

    [Range(1, 100000, ErrorMessage = "La página empieza en 1.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "El tamaño de página va de 1 a 50.")]
    public int PageSize { get; set; } = 10;
}

public class SaveProductRequest
{
    [Required(ErrorMessage = "Escribe el SKU.")]
    [RegularExpression("^[A-Za-z0-9-]{3,20}$", ErrorMessage = "Usa de 3 a 20 letras, números o guiones.")]
    public string Sku { get; set; } = "";

    [Required(ErrorMessage = "Escribe el nombre.")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
    public string Name { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Elige una categoría.")]
    public int CategoryId { get; set; }

    [Range(0.01, 9999999, ErrorMessage = "El precio debe ser mayor que 0.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "El stock mínimo va de 0 a 100,000.")]
    public int MinStock { get; set; }
}

public class CreateMovementRequest
{
    [Required(ErrorMessage = "Elige entrada o salida.")]
    [RegularExpression("^(IN|OUT)$", ErrorMessage = "El tipo debe ser IN u OUT.")]
    public string Type { get; set; } = "";

    [Range(1, 100000, ErrorMessage = "La cantidad va de 1 a 100,000.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Escribe el motivo.")]
    [StringLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string Reason { get; set; } = "";
}
