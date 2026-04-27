using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int count1 = 0;
        int count2 = 0;

        public Form1()
        {
            InitializeComponent();
            UpdateCountLabels();
        }

        private void CopyToRight_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox1.SelectedItems)
            {
                listBox2.Items.Add(item);
            }
            UpdateCountLabels();
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CopyToLeft_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox2.SelectedItems)
            {
                listBox1.Items.Add(item);
            }
            UpdateCountLabels();
        }

        private void MoveToRight_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox1.SelectedItems)
            {
                listBox2.Items.Add(item);
            }
            for (int i = listBox1.SelectedItems.Count - 1; i >= 0; i--)
            {
                int index = listBox1.SelectedIndices[i];
                object item = listBox1.Items[index];
                listBox1.Items.RemoveAt(index);
            }
            UpdateCountLabels();
        }

        private void MoveToLeft_Click(object sender, EventArgs e)
        {
            foreach (var item in listBox2.SelectedItems)
            {
                listBox1.Items.Add(item);
            }
            for (int i = listBox2.SelectedItems.Count - 1; i >= 0; i--)
            {
                int index = listBox2.SelectedIndices[i];
                object item = listBox2.Items[index];
                listBox2.Items.RemoveAt(index);
            }
            UpdateCountLabels();
        }

        private void deleteButton1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Действительно всё стереть?", "предупреждение", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                countLabel1.Text = "Всё стирается!";
                listBox1.Items.Clear();
            }
            else if (result == DialogResult.No)
                countLabel1.Text = "Не всё стирается!";
            else
                countLabel1.Text = "Отмена!";
        }

        private void deleteButton2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Действительно всё стереть?", "предупреждение", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                countLabel2.Text = "Всё стирается!";
                listBox2.Items.Clear();
            }
            else if (result == DialogResult.No)
            {
                countLabel2.Text = "Не всё стирается!";
            }
            else
            {
                countLabel2.Text = "Отмена!";
            }
        }

        private void UpdateCountLabels()
        {
            count1 = listBox1.Items.Count;
            count2 = listBox2.Items.Count;
            countLabel1.Text = $"Кол-во строк: {count1}";
            countLabel2.Text = $"Кол-во строк: {count2}";
        }
    }
}
