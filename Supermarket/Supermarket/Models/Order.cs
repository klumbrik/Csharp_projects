namespace SupermarketManagement.Models;

public class Order
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public string CustomerName { get; set; } = "";

    public string DeliveryAddress { get; set; } = "";

    public string Status { get; set; } = "";

    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> Items { get; set; }
        = new List<OrderItem>();
}