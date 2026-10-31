namespace Supermarket.Forms
{
    partial class ProductsForm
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
            lblSearch = new Label();
            lblCategory = new Label();
            txtSearch = new TextBox();
            cmbCategory = new ComboBox();
            dgvProducts = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            flowLayoutPanel2 = new FlowLayoutPanel();
            txtCategoryControl = new TextBox();
            lblCategoryControl = new Label();
            btnAddCategory = new Button();
            btnDeleteCategory = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(358, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(53, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ТОВАРЫ";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(167, 61);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(42, 15);
            lblSearch.TabIndex = 15;
            lblSearch.Text = "Поиск";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(167, 126);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(63, 15);
            lblCategory.TabIndex = 16;
            lblCategory.Text = "Категория";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(167, 79);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(202, 23);
            txtSearch.TabIndex = 17;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(167, 144);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(121, 23);
            cmbCategory.TabIndex = 18;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(167, 263);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(447, 98);
            dgvProducts.TabIndex = 19;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(167, 379);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 20;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(358, 379);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 21;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(539, 379);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 22;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = SystemColors.ActiveCaptionText;
            flowLayoutPanel2.Location = new Point(24, 27);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(753, 10);
            flowLayoutPanel2.TabIndex = 23;
            // 
            // txtCategoryControl
            // 
            txtCategoryControl.Location = new Point(377, 144);
            txtCategoryControl.Name = "txtCategoryControl";
            txtCategoryControl.Size = new Size(170, 23);
            txtCategoryControl.TabIndex = 24;
            txtCategoryControl.TextChanged += txtCategoryControl_TextChanged;
            // 
            // lblCategoryControl
            // 
            lblCategoryControl.AutoSize = true;
            lblCategoryControl.Location = new Point(377, 126);
            lblCategoryControl.Name = "lblCategoryControl";
            lblCategoryControl.Size = new Size(170, 15);
            lblCategoryControl.TabIndex = 25;
            lblCategoryControl.Text = "Добавить/Удалить категорию";
            // 
            // btnAddCategory
            // 
            btnAddCategory.Location = new Point(377, 173);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(73, 23);
            btnAddCategory.TabIndex = 26;
            btnAddCategory.Text = "Добавить";
            btnAddCategory.UseVisualStyleBackColor = true;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // btnDeleteCategory
            // 
            btnDeleteCategory.Location = new Point(167, 173);
            btnDeleteCategory.Name = "btnDeleteCategory";
            btnDeleteCategory.Size = new Size(75, 23);
            btnDeleteCategory.TabIndex = 27;
            btnDeleteCategory.Text = "Удалить";
            btnDeleteCategory.UseVisualStyleBackColor = true;
            btnDeleteCategory.Click += btnDeleteCategory_Click;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDeleteCategory);
            Controls.Add(btnAddCategory);
            Controls.Add(lblCategoryControl);
            Controls.Add(txtCategoryControl);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(cmbCategory);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvProducts);
            Controls.Add(txtSearch);
            Controls.Add(lblCategory);
            Controls.Add(lblSearch);
            Controls.Add(lblTitle);
            Name = "ProductsForm";
            Text = "ProductsForm";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTitle;
        private Label lblSearch;
        private Label lblCategory;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private DataGridView dgvProducts;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private FlowLayoutPanel flowLayoutPanel2;
        private TextBox txtCategoryControl;
        private Label lblCategoryControl;
        private Button btnAddCategory;
        private Button btnDeleteCategory;
    }
}