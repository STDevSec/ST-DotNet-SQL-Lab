using System.ComponentModel.DataAnnotations;

namespace Reports.Api;

public class RegionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class SummaryDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalUnits { get; set; }
    public int SalesCount { get; set; }
    public decimal AverageTicket { get; set; }
}

public class MonthlySalesDto
{
    public string Month { get; set; } = "";
    public decimal Revenue { get; set; }
    public int Units { get; set; }
}

public class ProductSalesDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal Revenue { get; set; }
    public int Units { get; set; }
}

public class RegionSalesDto
{
    public int RegionId { get; set; }
    public string RegionName { get; set; } = "";
    public decimal Revenue { get; set; }
    public int Units { get; set; }
}

public class SaleDto
{
    public int Id { get; set; }
    public string SaleDate { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string RegionName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Total { get; set; }
}

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}

/// <summary>Filtros que comparten todos los reportes. Las fechas incluyen el primer y el último día.</summary>
public class ReportFilter : IValidatableObject
{
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int? RegionId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (From > To)
            yield return new ValidationResult("La fecha inicial no puede ser posterior a la final.", [nameof(From)]);
    }

    /// <summary>Parámetros listos para SQL.</summary>
    public object ToSql() => new { From = From?.ToDateTime(default), To = To?.ToDateTime(default), RegionId };
}

public class TopProductsFilter : ReportFilter
{
    [Range(1, 20, ErrorMessage = "El top va de 1 a 20.")]
    public int Top { get; set; } = 5;
}

public class SalesFilter : ReportFilter
{
    [Range(1, 100000, ErrorMessage = "La página empieza en 1.")]
    public int Page { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "El tamaño de página va de 1 a 50.")]
    public int PageSize { get; set; } = 10;
}
