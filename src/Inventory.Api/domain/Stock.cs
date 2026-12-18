namespace Inventory.Api.domain;

public class Stock
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int WarehouseId { get; set; }

    public int Quantity { get; set; }
    
    public Warehouse Warehouse { get; set; } = null!;
}