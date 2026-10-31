namespace Supermarket.Forms
{
    partial class CashierForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            txtSearch = new TextBox();
            cmbProduct = new ComboBox();
            numQuantity = new NumericUpDown();
            btnAdd = new Button();
            btnPay = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            lblProduct = new Label();
            lblQuantity = new Label();
            lblTotal = new Label();
            flowLayoutPanel7 = new FlowLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            dgvCart = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(373, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(46, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "КАССА";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(138, 58);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(138, 141);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(149, 23);
            cmbProduct.TabIndex = 2;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(138, 185);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(120, 23);
            numQuantity.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(138, 221);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(138, 397);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(196, 23);
            btnPay.TabIndex = 5;
            btnPay.Text = "Оплатить";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(554, 397);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(103, 23);
            btnClear.TabIndex = 6;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(138, 40);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(82, 15);
            lblSearch.TabIndex = 7;
            lblSearch.Text = "Поиск товара";
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(138, 123);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(39, 15);
            lblProduct.TabIndex = 8;
            lblProduct.Text = "Товар";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(138, 167);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(72, 15);
            lblQuantity.TabIndex = 9;
            lblQuantity.Text = "Количество";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(138, 364);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(49, 15);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "ИТОГО:";
            // 
            // flowLayoutPanel7
            // 
            flowLayoutPanel7.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel7.Location = new Point(25, 96);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            flowLayoutPanel7.Size = new Size(753, 10);
            flowLayoutPanel7.TabIndex = 16;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel1.Location = new Point(25, 260);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(753, 10);
            flowLayoutPanel1.TabIndex = 16;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(138, 277);
            dgvCart.Name = "dgvCart";
            dgvCart.Size = new Size(519, 84);
            dgvCart.TabIndex = 17;
            // 
            // CashierForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvCart);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(flowLayoutPanel7);
            Controls.Add(lblTotal);
            Controls.Add(lblQuantity);
            Controls.Add(lblProduct);
            Controls.Add(lblSearch);
            Controls.Add(btnClear);
            Controls.Add(btnPay);
            Controls.Add(btnAdd);
            Controls.Add(numQuantity);
            Controls.Add(cmbProduct);
            Controls.Add(txtSearch);
            Controls.Add(lblTitle);
            Name = "CashierForm";
            Text = "CashierForm";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtSearch;
        private ComboBox cmbProduct;
        private NumericUpDown numQuantity;
        private Button btnAdd;
        private Button btnPay;
        private Button btnClear;
        private Label lblSearch;
        private Label lblProduct;
        private Label lblQuantity;
        private Label lblTotal;
        private FlowLayoutPanel flowLayoutPanel7;
        private FlowLayoutPanel flowLayoutPanel1;
        private DataGridView dgvCart;
    }
}