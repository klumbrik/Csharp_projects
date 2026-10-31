namespace Supermarket.Forms
{
    partial class OrderEditForm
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
            label1 = new Label();
            txtCustomerName = new TextBox();
            label2 = new Label();
            cmbProduct = new ComboBox();
            label3 = new Label();
            numQuantity = new NumericUpDown();
            btnAddItem = new Button();
            dgvItems = new DataGridView();
            lblTotalAmount = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            flowLayoutPanel7 = new FlowLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            cmbStatus = new ComboBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(349, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(90, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "НОВЫЙ ЗАКАЗ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(145, 73);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 1;
            label1.Text = "Имя клиента";
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(145, 91);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(149, 23);
            txtCustomerName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(145, 166);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 3;
            label2.Text = "Товар";
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(145, 184);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(121, 23);
            cmbProduct.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(358, 274);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 5;
            label3.Text = "Количество";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(334, 292);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(120, 23);
            numQuantity.TabIndex = 6;
            // 
            // btnAddItem
            // 
            btnAddItem.Location = new Point(320, 321);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(150, 23);
            btnAddItem.TabIndex = 7;
            btnAddItem.Text = "Добавить в заказ";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(52, 350);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(712, 127);
            dgvItems.TabIndex = 8;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(173, 506);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(36, 15);
            lblTotalAmount.TabIndex = 9;
            lblTotalAmount.Text = "Итог:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(173, 541);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(135, 23);
            btnSave.TabIndex = 10;
            btnSave.Text = "Сохранить заказ";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(459, 541);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(125, 23);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // flowLayoutPanel7
            // 
            flowLayoutPanel7.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel7.Location = new Point(12, 250);
            flowLayoutPanel7.Name = "flowLayoutPanel7";
            flowLayoutPanel7.Size = new Size(753, 10);
            flowLayoutPanel7.TabIndex = 16;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel1.Location = new Point(12, 134);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(753, 10);
            flowLayoutPanel1.TabIndex = 16;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel2.Location = new Point(12, 41);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(753, 10);
            flowLayoutPanel2.TabIndex = 16;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(561, 321);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(121, 23);
            cmbStatus.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(561, 300);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 18;
            label4.Text = "Status";
            // 
            // OrderEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 662);
            Controls.Add(label4);
            Controls.Add(cmbStatus);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(flowLayoutPanel7);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblTotalAmount);
            Controls.Add(dgvItems);
            Controls.Add(btnAddItem);
            Controls.Add(numQuantity);
            Controls.Add(label3);
            Controls.Add(cmbProduct);
            Controls.Add(label2);
            Controls.Add(txtCustomerName);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Name = "OrderEditForm";
            Text = "OrderEditForm";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private TextBox txtCustomerName;
        private Label label2;
        private ComboBox cmbProduct;
        private Label label3;
        private NumericUpDown numQuantity;
        private Button btnAddItem;
        private DataGridView dgvItems;
        private Label lblTotalAmount;
        private Button btnSave;
        private Button btnCancel;
        private FlowLayoutPanel flowLayoutPanel7;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel2;
        private ComboBox cmbStatus;
        private Label label4;
    }
}