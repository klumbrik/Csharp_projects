using Microsoft.EntityFrameworkCore;
using Supermarket.Services;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket.Forms
{
    public partial class ProductsForm : Form
    {
        private readonly AppDbContext _db;

        private readonly CategoryService _categoryService;

        public ProductsForm()
        {
            InitializeComponent();

            _db = new AppDbContext();
            _categoryService = new CategoryService(_db);

            this.Load += ProductsForm_Load;

            // ⚠️ чтобы не триггерилось раньше времени
            cmbCategory.SelectedIndexChanged -= cmbCategory_SelectedIndexChanged;
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();

            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
        }

        // 📦 КАТЕГОРИИ (с "Все")
        private void LoadCategories()
        {
            cmbCategory.DataSource = null;

            cmbCategory.DataSource = _categoryService.GetAllWithAllOption();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            cmbCategory.SelectedIndex = 0;
        }

        // 📦 ТОВАРЫ
        private void LoadProducts()
        {
            var query = _db.Products
                .Include(p => p.Company)
                .Include(p => p.Category)
                .AsQueryable();

            // 🔍 безопасный фильтр категории
            if (cmbCategory.SelectedItem is Category selectedCategory)
            {
                if (selectedCategory.Id != 0)
                {
                    query = query.Where(p => p.CategoryId == selectedCategory.Id);
                }
            }

            // 🔍 поиск
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query = query.Where(p => p.Name.Contains(txtSearch.Text));
            }

            // 📊 проекция для грида
            var result = query
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    Company = p.Company.Name,
                    Category = p.Category.Name,
                    p.Price,
                    p.StockQuantity
                })
                .ToList();

            dgvProducts.DataSource = result;
        }

        // 🔎 поиск
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // 📂 фильтр категории
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // ➕ добавить
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new ProductEditForm();
            form.ShowDialog();
            LoadProducts();
        }

        // ✏ редактировать
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Id"].Value);

            var form = new ProductEditForm(id);
            form.ShowDialog();

            LoadProducts();
        }

        // ❌ удалить
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Id"].Value);

            var product = _db.Products.Find(id);

            if (product != null)
            {
                _db.Products.Remove(product);
                _db.SaveChanges();
            }

            LoadProducts();
        }

        private void txtCategoryControl_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            //в будущем лучше вынести в сервис, но пока так
            if (cmbCategory.SelectedItem is not Category selected)
                return;

            if (selected.Id == 0)
            {
                MessageBox.Show("Нельзя удалить 'Все'");
                return;
            }

            var category = _db.Categories
                .Include(c => c.Products)
                .FirstOrDefault(c => c.Id == selected.Id);

            if (category == null)
                return;

            if (category.Products != null && category.Products.Any())
            {
                MessageBox.Show("Нельзя удалить категорию с товарами");
                return;
            }

            _db.Categories.Remove(category);
            _db.SaveChanges();

            LoadCategories();
            cmbCategory.SelectedIndex = 0;
            LoadProducts();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            //в будущем лучше вынести в сервис, но пока так
            var name = txtCategoryControl.Text?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название категории");
                return;
            }

            // проверка дублей
            bool exists = _db.Categories.Any(c => c.Name == name);

            if (exists)
            {
                MessageBox.Show("Такая категория уже существует");
                return;
            }

            _db.Categories.Add(new Category
            {
                Name = name
            });

            _db.SaveChanges();

            txtCategoryControl.Clear();

            LoadCategories();
        }
    }
}