using SupermarketManagement.Data;
using SupermarketManagement.Models;
using Microsoft.EntityFrameworkCore;

public class OrderService
{
    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public void CreateOrder(Order order)
    {
        order.CreatedAt = DateTime.Now;
        order.Status = "New";

        _db.Orders.Add(order);
        _db.SaveChanges();
    }

    public List<Order> GetAll()
    {
        return _db.Orders
            .Include(o => o.Items)
            .ToList();
    }

    public void ChangeStatus(int orderId, string status)
    {
        var order = _db.Orders.Find(orderId);
        if (order != null)
        {
            order.Status = status;
            _db.SaveChanges();
        }
    }
}