using Inventory.Api.domain;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.infrastructure;


public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Stock>()
            .HasOne(s => s.Warehouse)
            .WithMany(w => w.Stocks)
            .HasForeignKey(s=>s.WarehouseId);
        modelBuilder.Entity<Stock>()
            .HasIndex(s => new { s.ProductId, s.WarehouseId })
            .IsUnique();
        
    }
    
}