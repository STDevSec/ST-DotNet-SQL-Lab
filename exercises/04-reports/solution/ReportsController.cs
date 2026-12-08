using Microsoft.AspNetCore.Mvc;

namespace Reports.Api;

[ApiController]
[Route("api")]
public class ReportsController(ReportsService service) : ControllerBase
{
    // Ejemplo resuelto: GET /api/regions
    [HttpGet("regions")]
    public async Task<ActionResult<List<RegionDto>>> GetRegions()
        => Ok(await service.GetRegionsAsync());

    [HttpGet("reports/summary")]
    public async Task<ActionResult<SummaryDto>> GetSummary([FromQuery] ReportFilter filter)
    {
        return Ok(await service.GetSummaryAsync(filter));
    }

    [HttpGet("reports/monthly-sales")]
    public async Task<ActionResult<List<MonthlySalesDto>>> GetMonthlySales([FromQuery] ReportFilter filter)
    {
        return Ok(await service.GetMonthlySalesAsync(filter));
    }

    [HttpGet("reports/top-products")]
    public async Task<ActionResult<List<ProductSalesDto>>> GetTopProducts([FromQuery] TopProductsFilter filter)
    {
        return Ok(await service.GetTopProductsAsync(filter));
    }

    [HttpGet("reports/sales-by-region")]
    public async Task<ActionResult<List<RegionSalesDto>>> GetSalesByRegion([FromQuery] ReportFilter filter)
    {
        return Ok(await service.GetSalesByRegionAsync(filter));
    }

    [HttpGet("reports/sales")]
    public async Task<ActionResult<PagedResult<SaleDto>>> GetSales([FromQuery] SalesFilter filter)
    {
        return Ok(await service.GetSalesAsync(filter));
    }
}
