using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket.Forms
{
    public partial class CashierForm : Form
    {
        private readonly AppDbContext _db;

        private List<OrderItemView> _cart = new();

        public CashierForm()
        {
            InitializeComponent();

            _db = new AppDbContext();

            LoadProducts();
            UpdateTotal();
        }

        // 📦 товары
        private void LoadProducts()
        {
            cmbProduct.DataSource = _db.Products.ToList();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
        }

        // 🔍 поиск (фильтр ComboBox)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var filtered = _db.Products
                .Where(p => p.Name.Contains(txtSearch.Text))
                .ToList();

            cmbProduct.DataSource = filtered;
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
        }

        // ➕ добавить в корзину
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not Product product)
                return;

            int qty = (int)numQuantity.Value;

            var existing = _cart.FirstOrDefault(i => i.ProductId == product.Id);

            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _cart.Add(new OrderItemView
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Quantity = qty,
                    Price = product.Price
                });
            }

            RefreshCart();
            UpdateTotal();
        }

        // 📊 корзина
        private void RefreshCart()
        {
            dgvCart.DataSource = null;

            dgvCart.DataSource = _cart.Select(i => new
            {
                i.Name,
                i.Quantity,
                i.Price,
                Total = i.Quantity * i.Price
            }).ToList();
        }

        // 💰 итог
        private void UpdateTotal()
        {
            decimal total = _cart.Sum(i => i.Quantity * i.Price);
            lblTotal.Text = $"ИТОГО: {total} ₾";
        }

        // 💳 ОПЛАТА
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
                return;

            var order = new Order
            {
                CustomerName = "Walk-in customer",
                CreatedAt = DateTime.Now,
                Status = "Paid",
                TotalAmount = _cart.Sum(i => i.Quantity * i.Price)
            };

            _db.Orders.Add(order);
            _db.SaveChanges();

            foreach (var item in _cart)
            {
                var product = _db.Products.Find(item.ProductId);

                if (product != null)
                {
                    product.StockQuantity -= item.Quantity;
                }

                _db.OrderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _db.SaveChanges();

            MessageBox.Show("Оплата успешна!");

            _cart.Clear();
            RefreshCart();
            UpdateTotal();
        }

        // 🧹 очистить
        private void btnClear_Click(object sender, EventArgs e)
        {
            _cart.Clear();
            RefreshCart();
            UpdateTotal();
        }
    }
}