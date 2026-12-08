using Inventory.Api;

namespace Lab.Tests;

public class InventoryFixture() : ApiFixture<InventoryService>("02-inventory");

public class InventoryTests(InventoryFixture api) : IClassFixture<InventoryFixture>
{
    private async Task<int> CreateProductAsync(string sku)
    {
        var response = await api.Client.PostAsJsonAsync("/api/products", new { sku, name = "Temporal", categoryId = 1, price = 10, minStock = 2 });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var product = await response.Content.ReadFromJsonAsync<ProductDto>();
        Assert.Equal(0, product!.Stock);
        return product.Id;
    }

    private Task<HttpResponseMessage> MoveAsync(int id, string type, int quantity) =>
        api.Client.PostAsJsonAsync($"/api/products/{id}/movements", new { type, quantity, reason = "Prueba" });

    [Fact]
    public async Task Pages_do_not_repeat_products()
    {
        var first = await api.Client.GetFromJsonAsync<PagedResult<ProductDto>>("/api/products?search=-00&page=1&pageSize=5");
        var last = await api.Client.GetFromJsonAsync<PagedResult<ProductDto>>("/api/products?search=-00&page=3&pageSize=5");
        Assert.Equal(14, first!.TotalItems);
        Assert.Equal(3, first.TotalPages);
        Assert.Equal(5, first.Items.Count);
        Assert.Equal(4, last!.Items.Count);
        Assert.Empty(first.Items.Select(p => p.Id).Intersect(last.Items.Select(p => p.Id)));
    }

    [Fact]
    public async Task Low_stock_filter_only_returns_low_stock()
    {
        var result = await api.Client.GetFromJsonAsync<PagedResult<ProductDto>>("/api/products?search=-00&lowStock=true&pageSize=50");
        Assert.Equal(5, result!.TotalItems);
        Assert.All(result.Items, p => Assert.True(p.Stock <= p.MinStock && p.IsLowStock));
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("pageSize=51")]
    public async Task Invalid_page_returns_400(string query)
        => await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await api.Client.GetAsync("/api/products?" + query));

    [Fact]
    public async Task Update_keeps_stock_and_repeated_sku_returns_409()
    {
        var id = await CreateProductAsync("TMP-UPD");
        await MoveAsync(id, "IN", 7);
        var updated = await api.Client.PutAsJsonAsync($"/api/products/{id}", new { sku = "TMP-UPD", name = "Nuevo", categoryId = 2, price = 12, minStock = 1 });
        Assert.Equal(7, (await updated.Content.ReadFromJsonAsync<ProductDto>())!.Stock);
        await HttpAssert.ProblemAsync(HttpStatusCode.Conflict,
            await api.Client.PutAsJsonAsync($"/api/products/{id}", new { sku = "PAP-001", name = "Nuevo", categoryId = 2, price = 12, minStock = 1 }));
    }

    [Fact]
    public async Task Delete_works_only_without_movements()
    {
        var id = await CreateProductAsync("TMP-DEL");
        Assert.Equal(HttpStatusCode.NoContent, (await api.Client.DeleteAsync($"/api/products/{id}")).StatusCode);
        await HttpAssert.ProblemAsync(HttpStatusCode.Conflict, await api.Client.DeleteAsync("/api/products/1"));
    }

    [Fact]
    public async Task Rejected_exit_leaves_no_trace()
    {
        var id = await CreateProductAsync("TMP-MOV");
        var entry = await MoveAsync(id, "IN", 5);
        Assert.Equal(HttpStatusCode.Created, entry.StatusCode);
        Assert.Equal(5, (await entry.Content.ReadFromJsonAsync<MovementResult>())!.NewStock);

        await HttpAssert.ProblemAsync(HttpStatusCode.Conflict, await MoveAsync(id, "OUT", 6));
        Assert.Equal(5, (await api.Client.GetFromJsonAsync<ProductDto>($"/api/products/{id}"))!.Stock);
        Assert.Single((await api.Client.GetFromJsonAsync<List<MovementDto>>($"/api/products/{id}/movements"))!);
    }

    [Fact]
    public async Task Movement_for_unknown_product_returns_404()
        => await HttpAssert.ProblemAsync(HttpStatusCode.NotFound, await MoveAsync(99999, "IN", 1));
}
