using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2zadanie
{
    public partial class Form2 : Form
    {
        Form1 f1;
        public Form2(Form1 mainForm)
        {
            f1 = mainForm;
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.Text = f1.Controls["textBox1"].Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            f1.Controls["textBox1"].Text = textBox1.Text;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text += (int.Parse(textBox3.Text) + int.Parse(textBox2.Text)).ToString();
        }
    }
}
