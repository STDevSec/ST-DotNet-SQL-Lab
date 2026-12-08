using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Reports.Api;

/// <summary>Consultas de solo lectura para los reportes.</summary>
public class ReportsService(SqlConnection db)
{
    // Mismo filtro para todas las consultas. Un parámetro en NULL significa "sin ese filtro".
    private const string Where = """
        WHERE (@From IS NULL OR s.SaleDate >= @From)
          AND (@To IS NULL OR s.SaleDate <= @To)
          AND (@RegionId IS NULL OR s.RegionId = @RegionId)
        """;

    public async Task<List<RegionDto>> GetRegionsAsync()
    {
        // Ejemplo resuelto
        return (await db.QueryAsync<RegionDto>("SELECT Id, Name FROM Regions ORDER BY Name")).AsList();
    }

    public async Task<SummaryDto> GetSummaryAsync(ReportFilter filter)
    {
        // TODO 1: ejecuta el procedimiento dbo.GetSalesSummary
        throw new NotImplementedException("TODO 1");
    }

    public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync(ReportFilter filter)
    {
        // TODO 2: ejecuta el procedimiento dbo.GetMonthlySales
        throw new NotImplementedException("TODO 2");
    }

    public async Task<List<ProductSalesDto>> GetTopProductsAsync(TopProductsFilter filter)
    {
        // TODO 3: agrupa las ventas por producto y trae los que más ingresos dan (JOIN, GROUP BY, TOP)
        throw new NotImplementedException("TODO 3");
    }

    public async Task<List<RegionSalesDto>> GetSalesByRegionAsync(ReportFilter filter)
    {
        // TODO 4: agrupa las ventas por región, de mayor a menor ingreso
        throw new NotImplementedException("TODO 4");
    }

    public async Task<PagedResult<SaleDto>> GetSalesAsync(SalesFilter filter)
    {
        // TODO 5: trae una página de ventas, la más reciente primero (OFFSET/FETCH), y el total de registros
        throw new NotImplementedException("TODO 5");
    }
}
