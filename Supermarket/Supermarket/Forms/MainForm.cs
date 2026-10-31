using Supermarket.Forms;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket
{
    public partial class MainForm : Form
    {
        private readonly AppDbContext _db;

        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
            _db = new AppDbContext();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadDashboard();

            if (!_db.Categories.Any())
            {
                _db.Categories.AddRange(
                    new Category { Name = "Напитки" },
                    new Category { Name = "Молочные" },
                    new Category { Name = "Фрукты" },
                    new Category { Name = "Бакалея" }
                );

                _db.SaveChanges();
            }
        }

        private void LoadDashboard()
        {
            // 1. Количество товаров
            lblProductsCount.Text =
                "Товаров в базе: " + _db.Products.Count();

            var todayOrders = _db.Orders
    .Where(o => o.CreatedAt.Date == DateTime.Today)
    .ToList();

            lblOrdersToday.Text =
                "Заказов сегодня: " + todayOrders.Count;

            lblRevenueToday.Text =
                "Выручка сегодня: " +
                todayOrders
                    .Where(o => o.Status == "Paid" || o.Status == "Delivered")
                    .Sum(o => o.TotalAmount)
                + " ₾";

            // 4. Последние заказы
            dgvLastOrders.DataSource = _db.Orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerName,
                    o.Status,
                    o.TotalAmount
                })
                .ToList();

        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            new ProductsForm().Show();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            new OrdersForm().Show();
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            new CashierForm().Show();
        }

        private void btnSupport_Click(object sender, EventArgs e)
        {
            new SupportForm().Show();
        }

        private void btnInverntory_Click(object sender, EventArgs e)
        {
            new InventoryForm().Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm().Show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _db.ChangeTracker.Clear();
            LoadDashboard();
        }
    }
}