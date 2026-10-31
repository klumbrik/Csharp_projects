using SupermarketManagement.Data;

public class ReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public decimal GetDailyRevenue()
    {
        return _db.Orders
            .Where(o => o.CreatedAt.Date == DateTime.Today)
            .Sum(o => o.TotalAmount);
    }

    public decimal GetMonthlyRevenue()
    {
        return _db.Orders
            .Where(o => o.CreatedAt.Month == DateTime.Now.Month)
            .Sum(o => o.TotalAmount);
    }
}