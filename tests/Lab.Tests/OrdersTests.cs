using Orders.Api;

namespace Lab.Tests;

public class OrdersFixture() : ApiFixture<OrdersService>("03-orders");

public class OrdersTests(OrdersFixture api) : IClassFixture<OrdersFixture>
{
    private const int Rice = 1, Beans = 2, Pot = 5; // la olla tiene 1 pieza

    private Task<HttpResponseMessage> OrderAsync(int customerId, params (int ProductId, int Quantity)[] items) =>
        api.Client.PostAsJsonAsync("/api/orders", new { customerId, items = items.Select(i => new { productId = i.ProductId, quantity = i.Quantity }) });

    private Task<int> StockAsync(int id) => api.ScalarAsync<int>($"SELECT Stock FROM Products WHERE Id = {id}");
    private Task<int> OrderCountAsync() => api.ScalarAsync<int>("SELECT COUNT(*) FROM Orders");

    [Fact]
    public async Task Seeded_total_matches_its_items()
    {
        var order = await api.Client.GetFromJsonAsync<OrderDto>("/api/orders/1");
        Assert.Equal(order!.Items.Sum(i => i.Subtotal), order.Total);
        Assert.Equal("Fonda Doña Lupita", order.CustomerName);
    }

    [Fact]
    public async Task Create_discounts_stock_and_cancel_returns_it_once()
    {
        var before = await StockAsync(Rice);
        var response = await OrderAsync(1, (Rice, 3), (Beans, 2));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var order = await response.Content.ReadFromJsonAsync<OrderDto>();
        Assert.Equal(3 * 32m + 2 * 41.5m, order!.Total);
        Assert.Equal(before - 3, await StockAsync(Rice));

        var cancelled = await api.Client.PostAsync($"/api/orders/{order.Id}/cancel", null);
        Assert.Equal("CANCELLED", (await cancelled.Content.ReadFromJsonAsync<OrderDto>())!.Status);
        Assert.Equal(before, await StockAsync(Rice));

        await HttpAssert.ProblemAsync(HttpStatusCode.Conflict, await api.Client.PostAsync($"/api/orders/{order.Id}/cancel", null));
        Assert.Equal(before, await StockAsync(Rice));
    }

    [Fact]
    public async Task Failed_order_rolls_back_everything()
    {
        var (stock, orders) = (await StockAsync(Rice), await OrderCountAsync());
        // El arroz alcanza; la olla no. No debe quedar nada guardado.
        await HttpAssert.ProblemAsync(HttpStatusCode.Conflict, await OrderAsync(1, (Rice, 1), (Pot, 50)));
        Assert.Equal(stock, await StockAsync(Rice));
        Assert.Equal(orders, await OrderCountAsync());
    }

    [Fact]
    public async Task Ten_buyers_one_piece_only_one_wins()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => OrderAsync(2, (Pot, 1))));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(9, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(0, await StockAsync(Pot));
    }

    [Fact]
    public async Task Opposite_item_order_does_not_deadlock()
    {
        var responses = await Task.WhenAll(Enumerable.Range(0, 16).Select(n =>
            n % 2 == 0 ? OrderAsync(1, (Rice, 1), (Beans, 1)) : OrderAsync(2, (Beans, 1), (Rice, 1))));
        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
    }

    [Fact]
    public async Task Invalid_orders_return_400()
    {
        await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await OrderAsync(1));
        await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await OrderAsync(1, (Rice, 1), (Rice, 1)));
        await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await OrderAsync(1, (Rice, -5)));
        await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await OrderAsync(999, (Rice, 1)));
        await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await OrderAsync(1, (999, 1)));
        await HttpAssert.ProblemAsync(HttpStatusCode.BadRequest, await api.Client.GetAsync("/api/orders?status=OTRO"));
    }

    [Fact]
    public async Task Unknown_order_returns_404()
    {
        await HttpAssert.ProblemAsync(HttpStatusCode.NotFound, await api.Client.GetAsync("/api/orders/99999"));
        await HttpAssert.ProblemAsync(HttpStatusCode.NotFound, await api.Client.PostAsync("/api/orders/99999/cancel", null));
    }
}
