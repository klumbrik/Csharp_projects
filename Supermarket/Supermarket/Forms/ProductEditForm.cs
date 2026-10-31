using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket.Forms
{
    public partial class ProductEditForm : Form
    {
        private readonly AppDbContext _db;
        private Product _product;
        private int? _productId;

        public ProductEditForm(int? productId = null)
        {
            InitializeComponent();

            numStock.Maximum = decimal.MaxValue;
            numPrice.Maximum = decimal.MaxValue;

            _db = new AppDbContext();
            _productId = productId;

            LoadData();
            LoadCategories();   // 🔥 ДОБАВИЛИ

            if (_productId != null)
                LoadProduct();
            
        }

        // 📦 загрузка компаний
        private void LoadData()
        {
            cmbCompany.DataSource = _db.Companies.ToList();
            cmbCompany.DisplayMember = "Name";
            cmbCompany.ValueMember = "Id";
        }

        // 📂 НОВЫЙ МЕТОД — категории
        private void LoadCategories()
        {
            var categories = _db.Categories.ToList();

            cmbCategory.DataSource = null;
            cmbCategory.DataSource = categories;

            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
        }

        // ✏️ загрузка товара при редактировании
        private void LoadProduct()
        {
            _product = _db.Products.Find(_productId);

            if (_product == null) return;

            txtName.Text = _product.Name;
            numPrice.Value = _product.Price;
            numStock.Value = _product.StockQuantity;

            cmbCompany.SelectedValue = _product.CompanyId;
            cmbCategory.SelectedValue = _product.CategoryId;
        }

        // 💾 SAVE
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_product == null)
            {
                _product = new Product();
                _db.Products.Add(_product);
            }

            _product.Name = txtName.Text;
            _product.Price = numPrice.Value;
            _product.StockQuantity = (int)numStock.Value;

            // ⚠️ защита от null/невалидных значений
            if (cmbCompany.SelectedValue != null)
                _product.CompanyId = (int)cmbCompany.SelectedValue;

            if (cmbCategory.SelectedValue != null)
                _product.CategoryId = (int)cmbCategory.SelectedValue;

            _db.SaveChanges();

            MessageBox.Show("Saved successfully!");
            this.Close();
        }

        // ❌ CANCEL
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}