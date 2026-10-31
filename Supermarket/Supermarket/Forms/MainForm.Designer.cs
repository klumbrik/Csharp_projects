namespace Supermarket
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Title = new Label();
            btnProducts = new Button();
            btnOrders = new Button();
            btnCashier = new Button();
            btnSupport = new Button();
            btnInverntory = new Button();
            btnReports = new Button();
            lblWelcome = new Label();
            lblProductsCount = new Label();
            lblOrdersToday = new Label();
            lblRevenueToday = new Label();
            label6 = new Label();
            dgvLastOrders = new DataGridView();
            appDbContextBindingSource = new BindingSource(components);
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLastOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)appDbContextBindingSource).BeginInit();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Location = new Point(271, 20);
            Title.Name = "Title";
            Title.Size = new Size(216, 15);
            Title.TabIndex = 0;
            Title.Text = "SUPERMARKET MANAGEMENT SYSTEM";
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(212, 65);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(100, 23);
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Товары";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(327, 65);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(100, 23);
            btnOrders.TabIndex = 2;
            btnOrders.Text = "Заказы";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnCashier
            // 
            btnCashier.Location = new Point(443, 65);
            btnCashier.Name = "btnCashier";
            btnCashier.Size = new Size(100, 23);
            btnCashier.TabIndex = 3;
            btnCashier.Text = "Касса";
            btnCashier.UseVisualStyleBackColor = true;
            btnCashier.Click += btnCashier_Click;
            // 
            // btnSupport
            // 
            btnSupport.Location = new Point(212, 120);
            btnSupport.Name = "btnSupport";
            btnSupport.Size = new Size(100, 23);
            btnSupport.TabIndex = 4;
            btnSupport.Text = "Поддержка";
            btnSupport.UseVisualStyleBackColor = true;
            btnSupport.Click += btnSupport_Click;
            // 
            // btnInverntory
            // 
            btnInverntory.Location = new Point(327, 120);
            btnInverntory.Name = "btnInverntory";
            btnInverntory.Size = new Size(100, 23);
            btnInverntory.TabIndex = 5;
            btnInverntory.Text = "Склад";
            btnInverntory.UseVisualStyleBackColor = true;
            btnInverntory.Click += btnInverntory_Click;
            // 
            // btnReports
            // 
            btnReports.Location = new Point(443, 120);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(100, 23);
            btnReports.TabIndex = 6;
            btnReports.Text = "Отчёты";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(212, 185);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(205, 15);
            lblWelcome.TabIndex = 7;
            lblWelcome.Text = "Добро пожаловать, Администратор";
            // 
            // lblProductsCount
            // 
            lblProductsCount.AutoSize = true;
            lblProductsCount.Location = new Point(212, 224);
            lblProductsCount.Name = "lblProductsCount";
            lblProductsCount.Size = new Size(94, 15);
            lblProductsCount.TabIndex = 8;
            lblProductsCount.Text = "Товаров в базе: ";
            // 
            // lblOrdersToday
            // 
            lblOrdersToday.AutoSize = true;
            lblOrdersToday.Location = new Point(212, 264);
            lblOrdersToday.Name = "lblOrdersToday";
            lblOrdersToday.Size = new Size(99, 15);
            lblOrdersToday.TabIndex = 9;
            lblOrdersToday.Text = "Заказов сегодня:";
            // 
            // lblRevenueToday
            // 
            lblRevenueToday.AutoSize = true;
            lblRevenueToday.Location = new Point(212, 307);
            lblRevenueToday.Name = "lblRevenueToday";
            lblRevenueToday.Size = new Size(104, 15);
            lblRevenueToday.TabIndex = 10;
            lblRevenueToday.Text = "Выручка сегодня:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(327, 385);
            label6.Name = "label6";
            label6.Size = new Size(111, 15);
            label6.TabIndex = 11;
            label6.Text = "Последние заказы:";
            // 
            // dgvLastOrders
            // 
            dgvLastOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLastOrders.Location = new Point(135, 414);
            dgvLastOrders.Name = "dgvLastOrders";
            dgvLastOrders.Size = new Size(523, 97);
            dgvLastOrders.TabIndex = 12;
            // 
            // appDbContextBindingSource
            // 
            appDbContextBindingSource.DataSource = typeof(SupermarketManagement.Data.AppDbContext);
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel1.Location = new Point(12, 159);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(753, 10);
            flowLayoutPanel1.TabIndex = 13;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel2.Location = new Point(12, 358);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(753, 10);
            flowLayoutPanel2.TabIndex = 14;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(614, 242);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 23);
            btnRefresh.TabIndex = 15;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 523);
            Controls.Add(btnRefresh);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(dgvLastOrders);
            Controls.Add(label6);
            Controls.Add(lblRevenueToday);
            Controls.Add(lblOrdersToday);
            Controls.Add(lblProductsCount);
            Controls.Add(lblWelcome);
            Controls.Add(btnReports);
            Controls.Add(btnInverntory);
            Controls.Add(btnSupport);
            Controls.Add(btnCashier);
            Controls.Add(btnOrders);
            Controls.Add(btnProducts);
            Controls.Add(Title);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvLastOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)appDbContextBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Button btnProducts;
        private Button btnOrders;
        private Button btnCashier;
        private Button btnSupport;
        private Button btnInverntory;
        private Button btnReports;
        private Label lblWelcome;
        private Label lblProductsCount;
        private Label lblOrdersToday;
        private Label lblRevenueToday;
        private Label label6;
        private DataGridView dgvLastOrders;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private BindingSource appDbContextBindingSource;
        private Button btnRefresh;
    }
}
