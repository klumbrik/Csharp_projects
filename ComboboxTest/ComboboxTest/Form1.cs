using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboboxTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("C++");
            comboBox1.Items.Add("C#");
            comboBox1.Items.Add("J++");
            comboBox1.Items.Add("F#");
            comboBox2.Items.Add("C++");
            comboBox2.Items.Add("C#");
            comboBox2.Items.Add("J++");
            comboBox2.Items.Add("F#");
            comboBox3.Items.Add("C++");
            comboBox3.Items.Add("C#");
            comboBox3.Items.Add("J++");
            comboBox3.Items.Add("F#");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label5.Text = "Выбран: " + comboBox1.Text;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            label6.Text = " Выбран: " + comboBox2.SelectedItem;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            label7.Text = " Выбран: " + comboBox3.Text;

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBox1.SelectedIndex;
            Object selectedItem = comboBox1.SelectedItem;
            MessageBox.Show("Selected Item Text: " + selectedItem + "\n" +
                "Index: " + selectedIndex.ToString());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBox2.SelectedIndex;
            Object selectedItem = comboBox2.SelectedItem;
            MessageBox.Show("Selected Item Text: " + selectedItem + "\n" +
            "Index: " + selectedIndex.ToString());
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int selectedIndex = comboBox3.SelectedIndex;
            Object selectedItem = comboBox3.SelectedItem;
            MessageBox.Show("Selected Item Text: " + selectedItem + "\n" +
            "Index: " + selectedIndex.ToString());
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }
    }
}
