using System.ComponentModel.DataAnnotations;
using Orders.Api;

namespace Lab.Tests;

/// <summary>Pruebas unitarias: no necesitan base de datos ni servidor.</summary>
public class ValidationTests
{
    private static bool IsValid(object model) => Validator.TryValidateObject(model, new ValidationContext(model), null, true);

    [Theory]
    [InlineData("AB-1", true)]
    [InlineData("AB", false)]
    [InlineData("AB 1", false)]
    public void Sku_format(string sku, bool expected)
        => Assert.Equal(expected, IsValid(new Inventory.Api.SaveProductRequest { Sku = sku, Name = "X", CategoryId = 1, Price = 1 }));

    [Fact]
    public void Order_rejects_repeated_products()
        => Assert.False(IsValid(new CreateOrderRequest
        {
            CustomerId = 1,
            Items = [new() { ProductId = 1, Quantity = 1 }, new() { ProductId = 1, Quantity = 2 }]
        }));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(10, 1)]
    [InlineData(11, 2)]
    public void Total_pages(int total, int pages)
        => Assert.Equal(pages, new Inventory.Api.PagedResult<int>([], 1, 10, total).TotalPages);
}
