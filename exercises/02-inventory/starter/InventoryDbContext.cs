using Microsoft.EntityFrameworkCore;

namespace Inventory.Api;

/// <summary>Puente entre las clases de C# y las tablas de InventoryDB.</summary>
public class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
}
