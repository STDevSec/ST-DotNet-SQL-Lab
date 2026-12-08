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
        // TODO 1: responde 200 con el resumen
        throw new NotImplementedException("TODO 1");
    }

    [HttpGet("reports/monthly-sales")]
    public async Task<ActionResult<List<MonthlySalesDto>>> GetMonthlySales([FromQuery] ReportFilter filter)
    {
        // TODO 2: responde 200 con las ventas por mes
        throw new NotImplementedException("TODO 2");
    }

    [HttpGet("reports/top-products")]
    public async Task<ActionResult<List<ProductSalesDto>>> GetTopProducts([FromQuery] TopProductsFilter filter)
    {
        // TODO 3: responde 200 con los productos más vendidos
        throw new NotImplementedException("TODO 3");
    }

    [HttpGet("reports/sales-by-region")]
    public async Task<ActionResult<List<RegionSalesDto>>> GetSalesByRegion([FromQuery] ReportFilter filter)
    {
        // TODO 4: responde 200 con las ventas por región
        throw new NotImplementedException("TODO 4");
    }

    [HttpGet("reports/sales")]
    public async Task<ActionResult<PagedResult<SaleDto>>> GetSales([FromQuery] SalesFilter filter)
    {
        // TODO 5: responde 200 con una página del detalle
        throw new NotImplementedException("TODO 5");
    }
}
