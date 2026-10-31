using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Currency
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("USD");
            comboBox1.Items.Add("RUB");
            comboBox1.Items.Add("EUR");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CheckForTextBoxes();
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            CheckForTextBoxes();
        }

        private void CheckForTextBoxes()
        {
            if (decimal.TryParse(textBox1.Text, out decimal value) && (decimal.TryParse(textBox2.Text, out decimal rate)))
            {
                UpdateResult(rate, value);
            }
            else
            {
                resultLabel.Text = "Результат: оба текстбокса должны содержать числовые значения!";
            }
        }

        private void UpdateResult(decimal rate, decimal value)
        {
            resultLabel.Text = "Результат: ";

            if (comboBox1.SelectedItem == null)
            {
                resultLabel.Text += "Пожалуйста, выберите валюту!";
                return;
            }
            switch (comboBox1.SelectedItem.ToString())
            {
                case "USD":
                    resultLabel.Text += (value * rate).ToString() + " USD";
                    break;
                case "RUB":
                    resultLabel.Text += (value * rate).ToString() + " RUB";
                    break;
                case "EUR":
                    resultLabel.Text += (value * rate).ToString() + " EUR";
                    break;
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckForTextBoxes();
        }
    }
}
