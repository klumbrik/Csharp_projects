namespace MenuForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.нИИнститутыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.университетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Гр_1 = new System.Windows.Forms.ToolStripMenuItem();
            this.Гр_2 = new System.Windows.Forms.ToolStripMenuItem();
            this.предметыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.помощьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.иТToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.архитектураToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.бизнесToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Гр_3 = new System.Windows.Forms.ToolStripMenuItem();
            this.программированиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.математикаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.физикаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.нИИнститутыToolStripMenuItem,
            this.университетыToolStripMenuItem,
            this.предметыToolStripMenuItem,
            this.помощьToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(800, 24);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // нИИнститутыToolStripMenuItem
            // 
            this.нИИнститутыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.иТToolStripMenuItem,
            this.архитектураToolStripMenuItem,
            this.бизнесToolStripMenuItem});
            this.нИИнститутыToolStripMenuItem.Name = "нИИнститутыToolStripMenuItem";
            this.нИИнститутыToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.нИИнститутыToolStripMenuItem.Text = "Кафедры";
            // 
            // университетыToolStripMenuItem
            // 
            this.университетыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Гр_1,
            this.Гр_2,
            this.Гр_3});
            this.университетыToolStripMenuItem.Name = "университетыToolStripMenuItem";
            this.университетыToolStripMenuItem.Size = new System.Drawing.Size(61, 20);
            this.университетыToolStripMenuItem.Text = "Группы";
            // 
            // Гр_1
            // 
            this.Гр_1.Name = "Гр_1";
            this.Гр_1.Size = new System.Drawing.Size(180, 22);
            this.Гр_1.Text = "108459";
            this.Гр_1.Click += new System.EventHandler(this.group1ToolStripMenuItem_Click);
            // 
            // Гр_2
            // 
            this.Гр_2.Name = "Гр_2";
            this.Гр_2.Size = new System.Drawing.Size(180, 22);
            this.Гр_2.Text = "108449";
            this.Гр_2.Click += new System.EventHandler(this.group2ToolStripMenuItem1_Click);
            // 
            // предметыToolStripMenuItem
            // 
            this.предметыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.программированиеToolStripMenuItem,
            this.математикаToolStripMenuItem,
            this.физикаToolStripMenuItem});
            this.предметыToolStripMenuItem.Name = "предметыToolStripMenuItem";
            this.предметыToolStripMenuItem.Size = new System.Drawing.Size(76, 20);
            this.предметыToolStripMenuItem.Text = "Предметы";
            // 
            // помощьToolStripMenuItem
            // 
            this.помощьToolStripMenuItem.Name = "помощьToolStripMenuItem";
            this.помощьToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.помощьToolStripMenuItem.Text = "Помощь";
            // 
            // иТToolStripMenuItem
            // 
            this.иТToolStripMenuItem.Name = "иТToolStripMenuItem";
            this.иТToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.иТToolStripMenuItem.Text = "ИТ и управление";
            // 
            // архитектураToolStripMenuItem
            // 
            this.архитектураToolStripMenuItem.Name = "архитектураToolStripMenuItem";
            this.архитектураToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.архитектураToolStripMenuItem.Text = "Программная инженерия";
            // 
            // бизнесToolStripMenuItem
            // 
            this.бизнесToolStripMenuItem.Name = "бизнесToolStripMenuItem";
            this.бизнесToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.бизнесToolStripMenuItem.Text = "Компьютерные сети";
            // 
            // Гр_3
            // 
            this.Гр_3.Name = "Гр_3";
            this.Гр_3.Size = new System.Drawing.Size(180, 22);
            this.Гр_3.Text = "108439";
            this.Гр_3.Click += new System.EventHandler(this.group3toolStripMenuItem_Click);
            // 
            // программированиеToolStripMenuItem
            // 
            this.программированиеToolStripMenuItem.Name = "программированиеToolStripMenuItem";
            this.программированиеToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.программированиеToolStripMenuItem.Text = "Программирование";
            // 
            // математикаToolStripMenuItem
            // 
            this.математикаToolStripMenuItem.Name = "математикаToolStripMenuItem";
            this.математикаToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.математикаToolStripMenuItem.Text = "Математика";
            // 
            // физикаToolStripMenuItem
            // 
            this.физикаToolStripMenuItem.Name = "физикаToolStripMenuItem";
            this.физикаToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.физикаToolStripMenuItem.Text = "Физика";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem университетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem нИИнститутыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Гр_1;
        private System.Windows.Forms.ToolStripMenuItem Гр_2;
        private System.Windows.Forms.ToolStripMenuItem иТToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem архитектураToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem бизнесToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem предметыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem помощьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Гр_3;
        private System.Windows.Forms.ToolStripMenuItem программированиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem математикаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem физикаToolStripMenuItem;
    }
}

