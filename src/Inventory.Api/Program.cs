using Inventory.Api.domain;
using Inventory.Api.infrastructure;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // 1. Apply migrations
    await db.Database.MigrateAsync();

    // 2. Idempotently create the read-only user for other services
    await db.Database.ExecuteSqlRawAsync("""
         DO $$
         BEGIN
             IF NOT EXISTS (SELECT FROM pg_catalog.pg_roles WHERE rolname = 'inventory_reader_cs') THEN
                 CREATE USER inventory_reader_cs WITH PASSWORD 'InventoryRead123';
             END IF;
         END
         $$;

         GRANT CONNECT ON DATABASE inventorydb_fdw_cs TO inventory_reader_cs;
         GRANT USAGE ON SCHEMA public TO inventory_reader_cs;
         GRANT SELECT ON "Stocks", "Warehouses" TO inventory_reader_cs;
         """);

    // 3. Seed sample data
    if (!await db.Stocks.AnyAsync() && !await db.Warehouses.AnyAsync())
    {
        var warehouse1 = new Warehouse { Name = "Main Warehouse", Region = "Oromia", City = "Addis Ababa", Address = "Bole" };
        var warehouse2 = new Warehouse { Name = "Warehouse-branch-2", Region = "Sidama", City = "Hawassa", Address = "Atote" };
        var warehouse3 = new Warehouse { Name = "Warehouse-branch-3", Region = "Oromia", City = "Adama", Address = "Haddid" };

        db.Warehouses.AddRange(warehouse1, warehouse2, warehouse3);
        await db.SaveChangesAsync();

        db.Stocks.AddRange(
            new Stock { ProductId = 1, WarehouseId = warehouse1.Id, Quantity = 100 },
            new Stock { ProductId = 2, WarehouseId = warehouse2.Id, Quantity = 50 },
            new Stock { ProductId = 3, WarehouseId = warehouse3.Id, Quantity = 50 }
        );
        await db.SaveChangesAsync();
    }
}


app.UseHttpsRedirection();
app.Run();
