namespace SupermarketManagement.Models;

public class Receipt
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public decimal TotalAmount { get; set; }

    public int CashierId { get; set; }

    public Cashier Cashier { get; set; }

    public int OrderId { get; set; }

    public Order Order { get; set; }
}