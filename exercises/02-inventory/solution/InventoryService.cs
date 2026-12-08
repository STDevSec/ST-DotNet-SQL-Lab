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
        var query = db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var text = filter.Search.Trim();
            query = query.Where(p => p.Sku.Contains(text) || p.Name.Contains(text));
        }
        if (filter.CategoryId is not null)
            query = query.Where(p => p.CategoryId == filter.CategoryId);
        if (filter.LowStock)
            query = query.Where(p => p.Stock <= p.MinStock);

        var total = await query.CountAsync();
        var items = await ToDto(query
            .OrderBy(p => p.Sku)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)).ToListAsync();

        return new PagedResult<ProductDto>(items, filter.Page, filter.PageSize, total);
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        return await ToDto(db.Products.Where(p => p.Id == id)).SingleOrDefaultAsync() ?? throw NotFound(id);
    }

    public async Task<ProductDto> CreateAsync(SaveProductRequest request)
    {
        var product = new Product();
        db.Products.Add(product);
        await SaveAsync(product, request);
        return await GetByIdAsync(product.Id);
    }

    public async Task<ProductDto> UpdateAsync(int id, SaveProductRequest request)
    {
        var product = await db.Products.FindAsync(id) ?? throw NotFound(id);
        await SaveAsync(product, request);
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await db.Products.FindAsync(id) ?? throw NotFound(id);
        db.Products.Remove(product);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 547 })
        {
            // 547: la llave foránea protege el historial
            throw new ApiException(409, "No se puede eliminar: el producto tiene movimientos.");
        }
    }

    public async Task<List<MovementDto>> GetMovementsAsync(int productId)
    {
        if (!await db.Products.AnyAsync(p => p.Id == productId))
            throw NotFound(productId);

        return await db.StockMovements
            .Where(m => m.ProductId == productId)
            .OrderByDescending(m => m.Id)
            .Select(m => new MovementDto(m.Id, m.ProductId, m.Type, m.Quantity, m.Reason, m.CreatedAt))
            .ToListAsync();
    }

    public async Task<MovementResult> AddMovementAsync(int productId, CreateMovementRequest request)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var change = request.Type == "IN" ? request.Quantity : -request.Quantity;
        // Revisa y cambia en una sola instrucción: dos salidas a la vez no pueden dejar stock negativo
        var updated = await db.Products
            .Where(p => p.Id == productId && p.Stock + change >= 0)
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.Stock, p => p.Stock + change));

        if (updated == 0)
        {
            if (!await db.Products.AnyAsync(p => p.Id == productId))
                throw NotFound(productId);
            throw new ApiException(409, "No hay stock suficiente.");
        }

        var movement = new StockMovement
        {
            ProductId = productId, Type = request.Type, Quantity = request.Quantity,
            Reason = request.Reason.Trim(), CreatedAt = DateTime.UtcNow
        };
        db.StockMovements.Add(movement);
        await db.SaveChangesAsync();
        var stock = await db.Products.Where(p => p.Id == productId).Select(p => p.Stock).SingleAsync();
        await transaction.CommitAsync();

        return new MovementResult(new MovementDto(movement.Id, productId, movement.Type,
            movement.Quantity, movement.Reason, movement.CreatedAt), stock);
    }

    private async Task SaveAsync(Product product, SaveProductRequest request)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId))
            throw new ApiException(400, "La categoría no existe.");

        product.Sku = request.Sku.ToUpperInvariant();
        product.Name = request.Name.Trim();
        product.CategoryId = request.CategoryId;
        product.Price = request.Price;
        product.MinStock = request.MinStock;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new ApiException(409, "Ya existe un producto con ese SKU.");
        }
    }

    private static IQueryable<ProductDto> ToDto(IQueryable<Product> query) =>
        query.Select(p => new ProductDto(p.Id, p.Sku, p.Name, p.CategoryId, p.Category!.Name,
            p.Price, p.Stock, p.MinStock, p.Stock <= p.MinStock));

    private static ApiException NotFound(int id) => new(404, $"No existe el producto {id}.");
}
