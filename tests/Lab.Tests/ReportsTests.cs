using Reports.Api;

namespace Lab.Tests;

public class ReportsFixture() : ApiFixture<ReportsService>("04-reports");

public class ReportsTests(ReportsFixture api) : IClassFixture<ReportsFixture>
{
    [Theory]
    [InlineData("")]
    [InlineData("?from=2025-03-01&to=2025-05-31&regionId=2")]
    public async Task Every_report_adds_up_to_the_same_total(string query)
    {
        var summary = await api.Client.GetFromJsonAsync<SummaryDto>("/api/reports/summary" + query);
        var months = await api.Client.GetFromJsonAsync<List<MonthlySalesDto>>("/api/reports/monthly-sales" + query);
        var regions = await api.Client.GetFromJsonAsync<List<RegionSalesDto>>("/api/reports/sales-by-region" + query);

        Assert.True(summary!.TotalRevenue > 0);
        Assert.Equal(summary.TotalRevenue, months!.Sum(m => m.Revenue));
        Assert.Equal(summary.TotalRevenue, regions!.Sum(r => r.Revenue));
        Assert.Equal(query == "" ? 12 : 3, months!.Count);
        Assert.Equal(query == "" ? 4 : 1, regions!.Count);
    }

    [Fact]
    public async Task Top_products_respects_limit_and_order()
    {
        var rows = await api.Client.GetFromJsonAsync<List<ProductSalesDto>>("/api/reports/top-products?top=3");
        Assert.Equal(3, rows!.Count);
        Assert.Equal(rows.OrderByDescending(r => r.Revenue).Select(r => r.ProductId), rows.Select(r => r.ProductId));
    }

    [Fact]
    public async Task Sales_are_paged_without_repeats()
    {
        var first = await api.Client.GetFromJsonAsync<PagedResult<SaleDto>>("/api/reports/sales?page=1&pageSize=50");
        var second = await api.Client.GetFromJsonAsync<PagedResult<SaleDto>>("/api/reports/sales?page=2&pageSize=50");
        Assert.Equal(1200, first!.TotalItems);
        Assert.Equal(24, first.TotalPages);
        Assert.Equal(100, first.Items.Concat(second!.Items).Select(s => s.Id).Distinct().Count());
    }

    [Fact]
    public async Task Empty_period_returns_zeros()
    {
        var summary = await api.Client.GetFromJsonAsync<SummaryDto>("/api/reports/summary?from=2030-01-01");
        Assert.Equal(0, summary!.SalesCount);
        Assert.Equal(0, summary.TotalRevenue);
    }

    [Theory]
    [InlineData("summary?from=2025-05-01&to=2025-01-01")]
    [InlineData("top-products?top=21")]
    [InlineData("sales?page=0")]
    public async Task Invalid_filters_return_400(string url)
        => await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await api.Client.GetAsync("/api/reports/" + url));
}
