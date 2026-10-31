using SupermarketManagement.Data;
using SupermarketManagement.Models;

public class ProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public List<Product> GetAll()
    {
        return _db.Products.ToList();
    }

    public void Add(Product product)
    {
        _db.Products.Add(product);
        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var product = _db.Products.Find(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            _db.SaveChanges();
        }
    }

    public List<Product> Search(string name)
    {
        return _db.Products
            .Where(p => p.Name.Contains(name))
            .ToList();
    }
}