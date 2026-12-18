using DbConcepts.Api.domain;
using DbConcepts.Api.infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Create a scope to resolve scoped services
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    //apply migrations
    await db.Database.MigrateAsync();
    //enable the postgres_fdw extension
    await db.Database.ExecuteSqlRawAsync("""
         CREATE EXTENSION IF NOT EXISTS postgres_fdw;
         """);
    await db.Database.ExecuteSqlRawAsync("""
         DROP SERVER IF EXISTS inventory_server CASCADE;
         """);
    //register the remote Inventorydb server
    await db.Database.ExecuteSqlRawAsync("""
         CREATE SERVER IF NOT EXISTS inventory_server
         FOREIGN DATA WRAPPER postgres_fdw
         OPTIONS (host 'localhost', port '5432', dbname 'inventorydb_fdw_cs');
         """);

    //map the local postgres user to the remote inventory_reader user
    await db.Database.ExecuteSqlRawAsync("""
         CREATE USER MAPPING IF NOT EXISTS FOR postgres
         SERVER inventory_server
         OPTIONS (user 'inventory_reader_cs', password 'InventoryRead123');
         """);

    //local inventory schema
    await db.Database.ExecuteSqlRawAsync("""
         CREATE SCHEMA IF NOT EXISTS inventory;
         """);

    //if the foreign table definition is changed not to clash with cached stored definition of the table in schema
    await db.Database.ExecuteSqlRawAsync("""
         DROP FOREIGN TABLE IF EXISTS inventory."Stocks", inventory."Warehouses";
         """);

    //import the foreign tables from the remote server
    await db.Database.ExecuteSqlRawAsync("""
         IMPORT FOREIGN SCHEMA public
         LIMIT TO ("Stocks", "Warehouses")
         FROM SERVER inventory_server
         INTO inventory;
         """);
    
    //create or update the Normal View (always live data)
    await db.Database.ExecuteSqlRawAsync("""
         CREATE OR REPLACE VIEW vw_product_item_stock_warehouse AS
         SELECT
             p."Name" AS "ProductName",
             (oi."UnitPrice" * oi."Quantity") AS "Price",
             oi."OrderId" AS "OrderNo",
             s."Quantity" AS "StockQuantity",
             w."Region" AS "WarehouseRegion",
             w."City" AS "WarehouseCity",
             w."Address" AS "WarehouseAddress"
         FROM "Products" p
         JOIN "OrdersItems" oi ON p."Id" = oi."ProductId"
         JOIN inventory."Stocks" s ON p."Id" = s."ProductId"
         JOIN inventory."Warehouses" w ON s."WarehouseId" = w."Id";
         """);

    //create the Materialized View (cached snapshot on disk)
    await db.Database.ExecuteSqlRawAsync("""
         CREATE MATERIALIZED VIEW IF NOT EXISTS mw_product_item_stock_warehouse AS
         SELECT
             p."Name" AS "ProductName",
             (oi."UnitPrice" * oi."Quantity") AS "Price",
             oi."OrderId" AS "OrderNo",
             s."Quantity" AS "StockQuantity",
             w."Region" AS "WarehouseRegion",
             w."City" AS "WarehouseCity",
             w."Address" AS "WarehouseAddress"
         FROM "Products" p
         JOIN "OrdersItems" oi ON p."Id" = oi."ProductId"
         JOIN inventory."Stocks" s ON p."Id" = s."ProductId"
         JOIN inventory."Warehouses" w ON s."WarehouseId" = w."Id";
         """);


}


app.UseHttpsRedirection();
app.MapGet("/left-join", async (AppDbContext db) =>
{
    var result = await db.Customers
        .LeftJoin(
            db.Orders,
            customer => customer.Id,
            order => order.CustomerId,
            (customer, order) => new
            {
                customer, order
            }
        ).GroupBy(c => new { c.customer.Name, c.customer.Id })
        .Select(g =>
            new
            {
                name = g.Key.Name,
                customerId=g.Key.Id,
                total_order = g.Count(x => x.order.Id != null)
            }).ToListAsync();
    return result;
});
//
app.MapGet("/join-junk", async (AppDbContext db) =>
{
    var result = await db.Products
        .LeftJoin(
            db.OrdersItems,
            product => product.Id,
            orderItem => orderItem.ProductId,
            (product, item) => new { product, item }
        ).LeftJoin(
            db.Orders,
            x => x.item.OrderId,
            order => order.Id,
            (x, order) => new { x, order }
        ).Select(g =>
            new
            {
                prdouctName = g.x.product.Name,
                quantity = g.x.item.Quantity,
                price = g.x.item.UnitPrice,
                orderNo = g.order.Id
            }

        ).ToListAsync();
    return result;
});
app.MapGet("/join-pro", async (AppDbContext db) =>
{
    var result = await db.Products
        .LeftJoin(
            db.OrdersItems,
            product => product.Id,
            item => item.ProductId,
            (product, item) => new { product, item }
        ).GroupBy(x => new { x.product.Id, x.product.Name })
        .Select(g => new
        {
            name = g.Key.Name,
            unitOrdered = g.Sum(x => (int?)x.item.Quantity) ?? 0,
            noTimesOrdered = g.Count(x => x.item.OrderId != null)
        }).ToListAsync();
    return result;
});
app.MapGet("/join-to", async (AppDbContext db, int id) =>
{
    var result = await db.Customers
        .Join(
            db.Orders,
            customer => customer.Id,
            order => order.CustomerId,
            (Customer, Order) => new { Customer, Order }
        ).Join(
            db.OrdersItems,
            cor => cor.Order.Id,
            item => item.OrderId,
            (cor, item) => new { cor, item }
        ).GroupBy(x => new { x.cor.Customer.Name, x.cor.Customer.Id })
        .Select(g =>
            new
            {
                customerName = g.Key.Name,
                TotalPriceFoAllOrders = g.Sum(x => (decimal?)x.item.UnitPrice * x.item.Quantity) ?? 0
            }).ToListAsync();
    return result;
});
app.MapGet("/join-to/{id}", async (AppDbContext db, int id) =>
{
    var result = await db.Customers
        .Where(c=>c.Id==id)
        .Select(c =>
            new
            {
                customerName = c.Name,
                TotalPriceFoAllOrders = c.Orders
                    .SelectMany(o=>o.OrderItems)
                    .Sum(ot => (decimal?)ot.UnitPrice * ot.Quantity) ?? 0
            }).ToListAsync();
    return result;
});
app.MapGet("/fdw", async (AppDbContext db) =>
{
    var result = await db.Products
        .Join(
            db.OrdersItems,
            product => product.Id,
            item => item.ProductId,
            (product, item) => new { product, item }
        )
        .Join(
            db.Stocks,
            poi => poi.product.Id,
            stock => stock.ProductId,
            (poi, stock) => new { poi, stock }
        )
        .Join(
            db.Warehouses,
            pois => pois.stock.WarehouseId,
            warehouse => warehouse.Id,
            (pois, warehouse) => new { pois, warehouse }
        )
        .Select(poisw =>

            new
            {
                productName = poisw.pois.poi.product.Name,
                price = poisw.pois.poi.item.UnitPrice * poisw.pois.poi.item.Quantity,
                orderNo = poisw.pois.poi.item.OrderId,
                stockQuantity = poisw.pois.stock.Quantity,
                warehouseRegion = poisw.warehouse.Region,
                warehouseCity = poisw.warehouse.City,
                warehouseAddress = poisw.warehouse.Address
            }
        ).ToListAsync();
    return result;
});
app.MapGet("/nview", async (AppDbContext db) =>
{
    var result = await db.ProductItemsStockWareHouseViewNormal
        .ToListAsync();
    return result;
});

app.MapGet("/mview", async (AppDbContext db) =>
{
    var result = await db.ProductItemsStockWareHouseViewMaterialize
        .ToListAsync();
    return result;
});
app.MapGet("/rmview",  async  (AppDbContext db) =>
{
    var result = await db.Database.ExecuteSqlRawAsync("""
                  REFRESH MATERIALIZED VIEW mv_product_order_stock;);
                  """);
    return Results.Ok("Materialized view refreshed successfully.");
});
app.Run();