namespace DbConcepts.Api.domain;

public class ProductItemsStockWareHouseView
{
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int OrderNo { get; set; }
    public int StockQuantity { get; set; }
    public string WarehouseRegion { get; set; } = string.Empty;
    public string WarehouseCity { get; set; } = string.Empty;
    public string WarehouseAddress { get; set; } = string.Empty;
}
