using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _db;

        public CategoryService(AppDbContext db)
        {
            _db = db;
        }

        public List<Category> GetAllWithAllOption()
        {
            var categories = _db.Categories.ToList();

            categories.Insert(0, new Category
            {
                Id = 0,
                Name = "Все"
            });

            return categories;
        }
    }
}