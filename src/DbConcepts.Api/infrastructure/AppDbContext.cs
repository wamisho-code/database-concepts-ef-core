using DbConcepts.Api.domain;

namespace DbConcepts.Api.infrastructure;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrdersItems => Set<OrderItem>();
    public DbSet<StockForeignTable> Stocks => Set<StockForeignTable>();
    public DbSet<WarehouseForeignTabel> Warehouses => Set<WarehouseForeignTabel>();

    public DbSet<ProductItemsStockWareHouseView> ProductItemsStockWareHouseViewNormal =>
        Set<ProductItemsStockWareHouseView>("NormalView");

    public DbSet<ProductItemsStockWareHouseView> ProductItemsStockWareHouseViewMaterialize =>
        Set<ProductItemsStockWareHouseView>("MaterializedView");
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>()
            .HasKey(oi => new { oi.OrderId, oi.ProductId });
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId);
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId);

        modelBuilder.Entity<StockForeignTable>(e =>
        {
            e.ToTable("Stocks", "inventory", t => t.ExcludeFromMigrations());
            e.HasKey(s => s.Id);
        });
        modelBuilder.Entity<WarehouseForeignTabel>(e =>
        {
            e.ToTable("Warehouses", "inventory", t => t.ExcludeFromMigrations());
            e.HasKey(w => w.Id);
        });
        modelBuilder.SharedTypeEntity<ProductItemsStockWareHouseView>("NormalView", e =>
        {
            e.HasNoKey();
            e.ToView("vw_product_item_stock_warehouse");
        });
        
        modelBuilder.SharedTypeEntity<ProductItemsStockWareHouseView>("MaterializedView", e =>
        {
            e.HasNoKey();
            e.ToView("mw_product_item_stock_warehouse");
        });
    }
    
}