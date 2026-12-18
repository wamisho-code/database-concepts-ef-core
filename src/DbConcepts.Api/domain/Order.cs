namespace DbConcepts.Api.domain;

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    

    public Customer Customer { get; set; } = null!;
    
    public ICollection<OrderItem> OrderItems { get; set; }
        = new List<OrderItem>();
}