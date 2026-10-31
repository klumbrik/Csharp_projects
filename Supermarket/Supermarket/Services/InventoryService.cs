using SupermarketManagement.Data;
using SupermarketManagement.Models;

public class InventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public void CheckStock(int productId, int actualQuantity)
    {
        var product = _db.Products.Find(productId);

        if (product != null)
        {
            var check = new InventoryCheck
            {
                ProductId = productId,
                ExpectedQuantity = product.StockQuantity,
                ActualQuantity = actualQuantity,
                CheckDate = DateTime.Now
            };

            _db.InventoryChecks.Add(check);

            product.StockQuantity = actualQuantity;

            _db.SaveChanges();
        }
    }
}