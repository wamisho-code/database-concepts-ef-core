namespace Inventory.Api.domain;


public class Warehouse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}