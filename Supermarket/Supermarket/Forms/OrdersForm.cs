using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket.Forms
{
    public partial class OrdersForm : Form
    {
        private readonly AppDbContext _db;

        public OrdersForm()
        {
            InitializeComponent();
            _db = new AppDbContext();

            this.Load += OrdersForm_Load;
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadStatuses();
            LoadOrders();
        }

        // 📦 статусы
        private void LoadStatuses()
        {
            var statuses = new List<string>
            {
                "Все",
                "Pending",
                "Paid",
                "Delivered",
                "Cancelled"
            };

            cmbStatus.DataSource = statuses;
            cmbStatus.SelectedIndex = 0;
        }

        // 📦 загрузка заказов
        private void LoadOrders()
        {
            var query = _db.Orders.AsQueryable();

            // 🔍 поиск
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                query = query.Where(o =>
                    o.CustomerName.Contains(txtSearch.Text) ||
                    o.Id.ToString().Contains(txtSearch.Text));
            }

            // 📂 фильтр статуса
            if (cmbStatus.SelectedItem is string status &&
                status != "Все")
            {
                query = query.Where(o => o.Status == status);
            }

            var result = query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new
                {
                    o.Id,
                    o.CustomerName,
                    o.CreatedAt,
                    o.Status,
                    o.TotalAmount
                })
                .ToList();

            dgvOrders.DataSource = result;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new OrderEditForm();
            form.ShowDialog();
            LoadOrders();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["Id"].Value);

            var form = new OrderEditForm(id);
            form.ShowDialog();

            LoadOrders();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["Id"].Value);

            var order = _db.Orders.Find(id);

            if (order != null)
            {
                _db.Orders.Remove(order);
                _db.SaveChanges();
            }

            LoadOrders();
        }
    }
}