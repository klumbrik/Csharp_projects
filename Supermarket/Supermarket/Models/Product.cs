namespace SupermarketManagement.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int CompanyId { get; set; }

    public Company Company { get; set; }

    public int CategoryId { get; set; }

    public Category Category { get; set; }
}