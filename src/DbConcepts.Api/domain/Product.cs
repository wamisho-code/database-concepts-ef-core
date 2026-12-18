namespace DbConcepts.Api.domain;

public class Product
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();
}