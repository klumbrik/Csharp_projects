using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Models;

namespace SupermarketManagement.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<Cashier> Cashiers => Set<Cashier>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<InventoryCheck> InventoryChecks => Set<InventoryCheck>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;

        // 💥 папка Data рядом с exe
        var dataDir = Path.Combine(baseDir, "Data");

        if (!Directory.Exists(dataDir))
            Directory.CreateDirectory(dataDir);

        var dbPath = Path.Combine(dataDir, "supermarket.db");

        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(x => x.Price)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Order>()
            .Property(x => x.TotalAmount)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Receipt>()
            .Property(x => x.TotalAmount)
            .HasColumnType("decimal(10,2)");
    }
}