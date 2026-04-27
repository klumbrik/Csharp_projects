namespace WindowsFormsApp1
{
    partial class Form1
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
            this.deleteButton1 = new System.Windows.Forms.Button();
            this.deleteButton2 = new System.Windows.Forms.Button();
            this.CopyToRight = new System.Windows.Forms.Button();
            this.CopyToLeft = new System.Windows.Forms.Button();
            this.MoveToRight = new System.Windows.Forms.Button();
            this.MoveToLeft = new System.Windows.Forms.Button();
            this.ButtonClose = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.countLabel1 = new System.Windows.Forms.Label();
            this.countLabel2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // deleteButton1
            // 
            this.deleteButton1.Location = new System.Drawing.Point(100, 109);
            this.deleteButton1.Name = "deleteButton1";
            this.deleteButton1.Size = new System.Drawing.Size(63, 23);
            this.deleteButton1.TabIndex = 0;
            this.deleteButton1.Text = "DelAll";
            this.deleteButton1.UseVisualStyleBackColor = true;
            this.deleteButton1.Click += new System.EventHandler(this.deleteButton1_Click);
            // 
            // deleteButton2
            // 
            this.deleteButton2.Location = new System.Drawing.Point(370, 109);
            this.deleteButton2.Name = "deleteButton2";
            this.deleteButton2.Size = new System.Drawing.Size(75, 23);
            this.deleteButton2.TabIndex = 1;
            this.deleteButton2.Text = "DelAll";
            this.deleteButton2.UseVisualStyleBackColor = true;
            this.deleteButton2.Click += new System.EventHandler(this.deleteButton2_Click);
            // 
            // CopyToRight
            // 
            this.CopyToRight.Location = new System.Drawing.Point(234, 143);
            this.CopyToRight.Name = "CopyToRight";
            this.CopyToRight.Size = new System.Drawing.Size(75, 23);
            this.CopyToRight.TabIndex = 2;
            this.CopyToRight.Text = "Copy->";
            this.CopyToRight.UseVisualStyleBackColor = true;
            this.CopyToRight.Click += new System.EventHandler(this.CopyToRight_Click);
            // 
            // CopyToLeft
            // 
            this.CopyToLeft.Location = new System.Drawing.Point(234, 172);
            this.CopyToLeft.Name = "CopyToLeft";
            this.CopyToLeft.Size = new System.Drawing.Size(75, 23);
            this.CopyToLeft.TabIndex = 3;
            this.CopyToLeft.Text = "Copy<-";
            this.CopyToLeft.UseVisualStyleBackColor = true;
            this.CopyToLeft.Click += new System.EventHandler(this.CopyToLeft_Click);
            // 
            // MoveToRight
            // 
            this.MoveToRight.Location = new System.Drawing.Point(234, 201);
            this.MoveToRight.Name = "MoveToRight";
            this.MoveToRight.Size = new System.Drawing.Size(75, 23);
            this.MoveToRight.TabIndex = 4;
            this.MoveToRight.Text = "Move->";
            this.MoveToRight.UseVisualStyleBackColor = true;
            this.MoveToRight.Click += new System.EventHandler(this.MoveToRight_Click);
            // 
            // MoveToLeft
            // 
            this.MoveToLeft.Location = new System.Drawing.Point(234, 230);
            this.MoveToLeft.Name = "MoveToLeft";
            this.MoveToLeft.Size = new System.Drawing.Size(75, 23);
            this.MoveToLeft.TabIndex = 5;
            this.MoveToLeft.Text = "Move<-";
            this.MoveToLeft.UseVisualStyleBackColor = true;
            this.MoveToLeft.Click += new System.EventHandler(this.MoveToLeft_Click);
            // 
            // ButtonClose
            // 
            this.ButtonClose.Location = new System.Drawing.Point(234, 302);
            this.ButtonClose.Name = "ButtonClose";
            this.ButtonClose.Size = new System.Drawing.Size(75, 23);
            this.ButtonClose.TabIndex = 6;
            this.ButtonClose.Text = "Close";
            this.ButtonClose.UseVisualStyleBackColor = true;
            this.ButtonClose.Click += new System.EventHandler(this.ButtonClose_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Items.AddRange(new object[] {
            "Tbilisi",
            "Batumi",
            "Sankt-Peterburg",
            "Moscow",
            "Los-Angeles",
            "Baku",
            "Erevan"});
            this.listBox1.Location = new System.Drawing.Point(43, 138);
            this.listBox1.Name = "listBox1";
            this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBox1.Size = new System.Drawing.Size(120, 186);
            this.listBox1.TabIndex = 7;
            // 
            // listBox2
            // 
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Location = new System.Drawing.Point(370, 143);
            this.listBox2.Name = "listBox2";
            this.listBox2.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.listBox2.Size = new System.Drawing.Size(120, 186);
            this.listBox2.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(222, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Передача данных";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(47, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "ListBox1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(451, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "ListBox2";
            // 
            // countLabel1
            // 
            this.countLabel1.AutoSize = true;
            this.countLabel1.Location = new System.Drawing.Point(47, 332);
            this.countLabel1.Name = "countLabel1";
            this.countLabel1.Size = new System.Drawing.Size(73, 13);
            this.countLabel1.TabIndex = 12;
            this.countLabel1.Text = "Кол-во строк";
            // 
            // countLabel2
            // 
            this.countLabel2.AutoSize = true;
            this.countLabel2.Location = new System.Drawing.Point(372, 332);
            this.countLabel2.Name = "countLabel2";
            this.countLabel2.Size = new System.Drawing.Size(73, 13);
            this.countLabel2.TabIndex = 13;
            this.countLabel2.Text = "Кол-во строк";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(555, 450);
            this.Controls.Add(this.countLabel2);
            this.Controls.Add(this.countLabel1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.ButtonClose);
            this.Controls.Add(this.MoveToLeft);
            this.Controls.Add(this.MoveToRight);
            this.Controls.Add(this.CopyToLeft);
            this.Controls.Add(this.CopyToRight);
            this.Controls.Add(this.deleteButton2);
            this.Controls.Add(this.deleteButton1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button deleteButton1;
        private System.Windows.Forms.Button deleteButton2;
        private System.Windows.Forms.Button CopyToRight;
        private System.Windows.Forms.Button CopyToLeft;
        private System.Windows.Forms.Button MoveToRight;
        private System.Windows.Forms.Button MoveToLeft;
        private System.Windows.Forms.Button ButtonClose;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label countLabel1;
        private System.Windows.Forms.Label countLabel2;
    }
}

