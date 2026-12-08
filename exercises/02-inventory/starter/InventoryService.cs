using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api;

/// <summary>Reglas y acceso a datos del inventario.</summary>
public class InventoryService(InventoryDbContext db)
{
    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        // Ejemplo resuelto
        return await db.Categories.OrderBy(c => c.Name).Select(c => new CategoryDto(c.Id, c.Name)).ToListAsync();
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductQuery filter)
    {
        // TODO 1: filtra por texto (SKU o nombre), categoría y stock bajo; ordena por SKU y pagina con Skip/Take
        throw new NotImplementedException("TODO 1");
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        // TODO 2: busca un producto; si no existe, 404
        throw new NotImplementedException("TODO 2");
    }

    public async Task<ProductDto> CreateAsync(SaveProductRequest request)
    {
        // TODO 3: crea el producto con stock 0; categoría inexistente = 400, SKU repetido = 409
        throw new NotImplementedException("TODO 3");
    }

    public async Task<ProductDto> UpdateAsync(int id, SaveProductRequest request)
    {
        // TODO 4: actualiza los datos sin tocar el stock; si no existe, 404
        throw new NotImplementedException("TODO 4");
    }

    public async Task DeleteAsync(int id)
    {
        // TODO 5: borra el producto; si tiene movimientos, 409
        throw new NotImplementedException("TODO 5");
    }

    public async Task<List<MovementDto>> GetMovementsAsync(int productId)
    {
        // TODO 6: lista los movimientos, el más reciente primero; si el producto no existe, 404
        throw new NotImplementedException("TODO 6");
    }

    public async Task<MovementResult> AddMovementAsync(int productId, CreateMovementRequest request)
    {
        // TODO 7: en una transacción cambia el stock y guarda el movimiento; sin stock suficiente = 409
        throw new NotImplementedException("TODO 7");
    }

    private static IQueryable<ProductDto> ToDto(IQueryable<Product> query) =>
        query.Select(p => new ProductDto(p.Id, p.Sku, p.Name, p.CategoryId, p.Category!.Name,
            p.Price, p.Stock, p.MinStock, p.Stock <= p.MinStock));

    private static ApiException NotFound(int id) => new(404, $"No existe el producto {id}.");
}
