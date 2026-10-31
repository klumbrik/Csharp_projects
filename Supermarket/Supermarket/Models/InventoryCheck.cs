namespace SupermarketManagement.Models;

public class InventoryCheck
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; }

    public int ExpectedQuantity { get; set; }

    public int ActualQuantity { get; set; }

    public DateTime CheckDate { get; set; }

    public int Difference =>
        ActualQuantity - ExpectedQuantity;
}