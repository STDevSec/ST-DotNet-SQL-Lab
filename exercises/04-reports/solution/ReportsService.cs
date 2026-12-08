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
        return await db.QuerySingleAsync<SummaryDto>("dbo.GetSalesSummary", filter.ToSql(),
            commandType: CommandType.StoredProcedure);
    }

    public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync(ReportFilter filter)
    {
        return (await db.QueryAsync<MonthlySalesDto>("dbo.GetMonthlySales", filter.ToSql(),
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<List<ProductSalesDto>> GetTopProductsAsync(TopProductsFilter filter)
    {
        var parameters = new DynamicParameters(filter.ToSql());
        parameters.Add("Top", filter.Top);
        return (await db.QueryAsync<ProductSalesDto>($"""
            SELECT TOP (@Top) p.Id AS ProductId, p.Name AS ProductName,
                   SUM(s.Quantity * s.UnitPrice) AS Revenue, SUM(s.Quantity) AS Units
            FROM Sales s
            JOIN Products p ON p.Id = s.ProductId
            {Where}
            GROUP BY p.Id, p.Name
            ORDER BY Revenue DESC, p.Id
            """, parameters)).AsList();
    }

    public async Task<List<RegionSalesDto>> GetSalesByRegionAsync(ReportFilter filter)
    {
        return (await db.QueryAsync<RegionSalesDto>($"""
            SELECT r.Id AS RegionId, r.Name AS RegionName,
                   SUM(s.Quantity * s.UnitPrice) AS Revenue, SUM(s.Quantity) AS Units
            FROM Sales s
            JOIN Regions r ON r.Id = s.RegionId
            {Where}
            GROUP BY r.Id, r.Name
            ORDER BY Revenue DESC, r.Id
            """, filter.ToSql())).AsList();
    }

    public async Task<PagedResult<SaleDto>> GetSalesAsync(SalesFilter filter)
    {
        var parameters = new DynamicParameters(filter.ToSql());
        parameters.Add("Skip", (filter.Page - 1) * filter.PageSize);
        parameters.Add("Take", filter.PageSize);

        var total = await db.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM Sales s {Where}", parameters);
        var items = (await db.QueryAsync<SaleDto>($"""
            SELECT s.Id, CONVERT(CHAR(10), s.SaleDate, 126) AS SaleDate, p.Name AS ProductName, r.Name AS RegionName,
                   s.Quantity, s.Quantity * s.UnitPrice AS Total
            FROM Sales s
            JOIN Products p ON p.Id = s.ProductId
            JOIN Regions r ON r.Id = s.RegionId
            {Where}
            ORDER BY s.SaleDate DESC, s.Id DESC
            OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY
            """, parameters)).AsList();

        return new PagedResult<SaleDto>(items, filter.Page, filter.PageSize, total);
    }
}
