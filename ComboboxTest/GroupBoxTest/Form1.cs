using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace GroupBoxTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) //выбор грузинского языка
        {
            if (radioButton1.Checked)
            {
                groupBox2.Text = "საგამოცდო საგნები";
                button2.Text = "აირჩიეთ";
                checkBox1.Text = "ოო-პროგრამირება";
                checkBox2.Text = "ოპერაციათა კვლევა";
                checkBox3.Text = "მონაცემთა ბაზების აგება";
                checkBox9.Text = "გრაფული მოდელები";
                checkBox5.Text = "სისტემების დაპროექტება";
                label5.Text = "თანხა :";
                label6.Text = "ლარი";
            }
            else if (radioButton2.Checked)// выбор английского языка
            {
                groupBox2.Text = "Curses";
                button2.Text = "Choice";
                checkBox1.Text = "OO-Programming";

                checkBox2.Text = "Oprational research";
                checkBox3.Text = "DB Systems building";
                checkBox9.Text = "Graph-modeling";
                checkBox5.Text = "Projecting of Systems";
                label5.Text = "Money :";
                label6.Text = "GLari";
            }
            else if (radioButton5.Checked)// выбор русского языка
            {
                groupBox2.Text = "Предметы";
                button2.Text = "Выбор";
                checkBox1.Text = "OO-программирование";
                checkBox2.Text = "Исследование операций";
                checkBox3.Text = "Построение баз данных";
                checkBox9.Text = "Графовые модели";
                checkBox5.Text = "Проектирование систем";
                label5.Text = "Стоимость:";
                label6.Text = "GLari";
            }
            else// выбор немецкого языка
            {
                groupBox2.Text = "Fachdisziplinen";
                button2.Text = "Wählen Sie bitte";
                checkBox1.Text = "OO-Programmierung";
                checkBox2.Text = "Operationsforschung";
                checkBox3.Text = "Entwicklung von Datenbanken";
                checkBox9.Text = "Graphische Modelen";
                checkBox5.Text = "Systemsentwurf";
                label5.Text = "Kosten :";
                label6.Text = "GLari";
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {// кредиты по курам ----
            int s = 0;
            double Sum = 0;
            if (checkBox1.Checked) s += 6;
            if (checkBox2.Checked) s += 5;
            if (checkBox3.Checked) s += 6;
            if (checkBox9.Checked) s += 5;
            if (checkBox5.Checked) s += 8;
            // расчет суммы оплаты соответствующих кредитов
            Sum = s * 37.5;
            label3.Text = s.ToString();
            label9.Text = Sum.ToString();
        }
        private void button3_Click(object sender, EventArgs e)
        { Close(); }

    }
}


    
