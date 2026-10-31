namespace SupermarketManagement.Models;

public class Cashier
{
    public int Id { get; set; }

    public string FullName { get; set; } = "";

    public ICollection<Receipt> Receipts { get; set; }
        = new List<Receipt>();
}