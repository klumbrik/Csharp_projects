using Microsoft.EntityFrameworkCore;
using SupermarketManagement.Data;
using SupermarketManagement.Models;

namespace Supermarket.Forms
{
    public partial class OrderEditForm : Form
    {
        private readonly AppDbContext _db;

        private List<OrderItemView> _items = new();
        private Order _order;
        private int? _orderId;

        private bool _isEditMode => _orderId.HasValue;

        // ➕ CREATE
        public OrderEditForm()
        {
            InitializeComponent();

            _db = new AppDbContext();

            numQuantity.Minimum = 1;
            numQuantity.Maximum = 1000;

            LoadProducts();
            LoadStatuses();

            cmbStatus.SelectedIndex = 0;

            _items = new List<OrderItemView>();
            UpdateTotal();
        }

        // ✏ EDIT
        public OrderEditForm(int orderId) : this()
        {
            _orderId = orderId;
            LoadOrder(orderId);
        }

        // 📦 STATUSES
        private void LoadStatuses()
        {
            cmbStatus.DataSource = new List<string>
            {
                "Pending",
                "Paid",
                "Delivered",
                "Cancelled"
            };
        }

        // 📦 LOAD ORDER
        private void LoadOrder(int orderId)
        {
            _order = _db.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.Id == orderId);

            if (_order == null) return;

            txtCustomerName.Text = _order.CustomerName;
            cmbStatus.SelectedItem = _order.Status;

            _items = _order.Items.Select(i => new OrderItemView
            {
                ProductId = i.ProductId,
                Name = i.Product.Name,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList();

            RefreshGrid();
            UpdateTotal();
        }

        // 📦 PRODUCTS
        private void LoadProducts()
        {
            cmbProduct.DataSource = _db.Products.ToList();
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
        }

        // ➕ ADD ITEM
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not Product product)
                return;

            int qty = (int)numQuantity.Value;

            var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);

            if (existing != null)
                existing.Quantity += qty;
            else
            {
                _items.Add(new OrderItemView
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Quantity = qty,
                    Price = product.Price
                });
            }

            RefreshGrid();
            UpdateTotal();
        }

        // 📊 GRID
        private void RefreshGrid()
        {
            dgvItems.DataSource = null;

            dgvItems.DataSource = _items.Select(i => new
            {
                i.Name,
                i.Quantity,
                i.Price,
                Total = i.Quantity * i.Price
            }).ToList();
        }

        // 💰 TOTAL
        private void UpdateTotal()
        {
            decimal total = _items.Sum(i => i.Quantity * i.Price);
            lblTotalAmount.Text = $"Итого: {total} ₾";
        }

        // 💥 BUSINESS LOGIC (STOCK UPDATE)
        private void ApplyStatusLogic()
        {
            if (_order.Status == "Paid")
            {
                var items = _db.OrderItems
                    .Where(x => x.OrderId == _order.Id)
                    .ToList();

                foreach (var item in items)
                {
                    var product = _db.Products.Find(item.ProductId);

                    if (product != null)
                    {
                        product.StockQuantity -= item.Quantity;

                        if (product.StockQuantity < 0)
                            product.StockQuantity = 0;
                    }
                }
            }
        }

        // 💾 SAVE
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0) return;

            string newStatus = cmbStatus.SelectedItem.ToString();

            if (_isEditMode)
            {
                _order.CustomerName = txtCustomerName.Text;
                _order.Status = newStatus;
                _order.TotalAmount = _items.Sum(i => i.Quantity * i.Price);

                var oldItems = _db.OrderItems
                    .Where(x => x.OrderId == _order.Id);

                _db.OrderItems.RemoveRange(oldItems);

                // ⚡ apply logic ONLY when transitioning to Paid
                if (_order.Status != "Paid" && newStatus == "Paid")
                {
                    _order.Status = "Paid";
                    ApplyStatusLogic();
                }
            }
            else
            {
                _order = new Order
                {
                    CustomerName = txtCustomerName.Text,
                    CreatedAt = DateTime.Now,
                    Status = newStatus,
                    TotalAmount = _items.Sum(i => i.Quantity * i.Price)
                };

                _db.Orders.Add(_order);
                _db.SaveChanges();
            }

            foreach (var item in _items)
            {
                _db.OrderItems.Add(new OrderItem
                {
                    OrderId = _order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            _db.SaveChanges();

            MessageBox.Show("Order saved!");
            Close();
        }

        // ❌ CANCEL
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}