using SupermarketManagement.Models;
using SupermarketManagement.Data;

namespace Supermarket.Data
{
    internal class DbInitializer
    {
        public static void Initialize()
        {
            using var db = new AppDbContext();

            db.Database.EnsureCreated();

            // Категории
            if (!db.Categories.Any())
            {
                db.Categories.AddRange(
                    new Category { Name = "Напитки" },
                    new Category { Name = "Молочные продукты" },
                    new Category { Name = "Фрукты" },
                    new Category { Name = "Бакалея" },
                    new Category { Name = "Снэки" }
                );

                db.SaveChanges();
            }

            // Компании
            if (!db.Companies.Any())
            {
                db.Companies.AddRange(
                    new Company { Name = "Coca-Cola" },
                    new Company { Name = "Local Farm" },
                    new Company { Name = "Nestle" }
                );

                db.SaveChanges();
            }

            // Товары
            if (!db.Products.Any())
            {
                var drinks = db.Categories.First(c => c.Name == "Напитки");
                var dairy = db.Categories.First(c => c.Name == "Молочные продукты");

                var coca = db.Companies.First(c => c.Name == "Coca-Cola");
                var local = db.Companies.First(c => c.Name == "Local Farm");

                db.Products.AddRange(
                    new Product
                    {
                        Name = "Coca Cola",
                        Price = 2.50m,
                        StockQuantity = 120,
                        CategoryId = drinks.Id,
                        CompanyId = coca.Id
                    },
                    new Product
                    {
                        Name = "Milk",
                        Price = 3.10m,
                        StockQuantity = 45,
                        CategoryId = dairy.Id,
                        CompanyId = local.Id
                    }
                );

                db.SaveChanges();
            }
        }
    }
}
