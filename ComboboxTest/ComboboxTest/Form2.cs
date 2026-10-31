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

namespace ComboboxTest
{
    public partial class Form2 : Form
    {
        int fa = 0;
        string itemU, itemF, itemS;

        public Form2()
        {
            InitializeComponent();
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Тбилисский Государственный Университет"); // www.tsu.ge
            comboBox1.Items.Add("Грузинский Технический Университет"); // www.gtu.ge
            comboBox1.Items.Add("Тбилисский Гос.Медицинский Университет"); //www.tsmu.edu.ge

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndexU = comboBox1.SelectedIndex;
            Object selectedItemU = comboBox1.SelectedItem;
            itemU = selectedItemU.ToString();
            // MessageBox.Show("SelectedIndexU: " + selectedIndexU.ToString());
            switch (selectedIndexU)
            {
                case 0:
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Точных и естественных наук");
                    comboBox2.Items.Add("Юридический");
                    comboBox2.Items.Add("Гуманитарных наук");
                    comboBox2.Items.Add("Социальных и политических наук");
                    pictureBox1.Image = Image.FromFile("E:\\imagesUni\\GOS.png");
                    label4.Text = "Тбилиси, Проспект Ильи Чавчавадзе 1";
                    label5.Text = "222-22-22";
                    label6.Text = "www.stu.ge";
                    fa = 100;
                    break;
                case 1:
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Архитектуры и строителства");
                    comboBox2.Items.Add("Энергетики");
                    comboBox2.Items.Add("Информатики и систем управления");
                    comboBox2.Items.Add("Механико-транспортный");
                    comboBox2.Items.Add("Бизнес-инженерии");
                    comboBox2.Items.Add("Горно-геологический");
                    pictureBox1.Image = Image.FromFile("E:\\домашки\\инженерияШарп\\GTU.png");
                    label4.Text = "Тбилиси, ул. М. Костава, 77";
                    label5.Text = "237-37-37";
                    label6.Text = "www.gtu.ge";
                    fa = 101;
                    break;
                case 2:
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Лечебный (Медицинский)");
                    comboBox2.Items.Add("Стоматологический");
                    comboBox2.Items.Add("Фармацевтический");
                    comboBox2.Items.Add("Общественного здравоохранения");
                    comboBox2.Items.Add("спортивной медицины и реабилитации");
                    pictureBox1.Image = Image.FromFile("E:\\домашки\\инженерияШарп\\MED.png");
                    label4.Text = "Тбилиси, Важа-Пшавела 41";
                    label5.Text = "239-39-39";
                    label6.Text = "www.tsmu.edu.ge";
                    fa = 102;
                    break;
                case 3:
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Бизнесса ");
                    comboBox2.Items.Add("Инженерный ");
                    comboBox2.Items.Add("Права ");
                    comboBox2.Items.Add("Науки и исусства ");
                    pictureBox1.Image = Image.FromFile("D:\\VS_Ru\\WinCombo_IMG\\iliauni.jpg");
                    label4.Text = "Тбилиси, Проспект Ильи Чавчавадзе 101";
                    label5.Text = "239-39-39";
                    label6.Text = "www.iliauni.edu.ge";
                    fa = 103;
                    break;
                default: break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndexF = comboBox2.SelectedIndex;
            Object selectedItemF = comboBox2.SelectedItem;
            itemF = selectedItemF.ToString();
            // MessageBox.Show("SelectedIndexF: " + selectedIndexF.ToString());
            switch (fa)
            {
                case 100: // ТГУ
                    switch (selectedIndexF)
                    {
                        case 0:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("ФИЗ - МАТ");
                            comboBox3.Items.Add("Биологии");
                            comboBox3.Items.Add("Химии");
                            comboBox3.Items.Add("Компьютерныч Наук");
                            break;
                        case 1:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Уголовного права");
                            comboBox3.Items.Add("Гражданского права");
                            comboBox3.Items.Add("Административного права");
                            break;
                        case 2:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Истории Грузии ");
                            comboBox3.Items.Add("Географии ");
                            comboBox3.Items.Add("Филологии и журналистики ");
                            break;
                        case 3:
                        default: break;
                    }
                    break;
                case 101: // ГТУ
                    switch (selectedIndexF)
                    {
                        case 0:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Гражданского строительства");
                            comboBox3.Items.Add("Урбанистики ");
                            comboBox3.Items.Add("архитектуры ");
                            comboBox3.Items.Add("Железобетонные конструкции");
                            break;
                        case 1:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Гидроэнергетики ");
                            comboBox3.Items.Add("теплоэнергетики");
                            comboBox3.Items.Add("Атомная энергетика");
                            break;
                        case 2:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Компьютерной инженерии ");
                            comboBox3.Items.Add("Программной инженерии ");
                            comboBox3.Items.Add("Искусственный интеллект ");
                            break;
                        case 3:
                        default: break;
                    }
                    break;
                case 102: // სამედიცინო უნივ
                    switch (selectedIndexF)
                    {
                        case 0:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Психиатрии ");
                            comboBox3.Items.Add("Хирургии ");
                            comboBox3.Items.Add("Кардиологии ");
                            comboBox3.Items.Add("Терапии ");
                            break;
                        case 1:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Челюстно-лицевой хирургии ");
                            comboBox3.Items.Add("Терапии");
                            comboBox3.Items.Add("Протезирования ");
                            break;
                        case 2:
                            comboBox3.Items.Clear();
                            comboBox3.Items.Add("Фармацевтическая ");
                            comboBox3.Items.Add("Провизорское дело ");
                            comboBox3.Items.Add("Диагностическая деятельность ");
                            break;
                        case 3:
                        default: break;
                    }
                    break;
            }

            }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndexS = comboBox3.SelectedIndex;
            Object selectedItemS = comboBox3.SelectedItem;
            itemS = selectedItemS.ToString();
            label7.Text = "Вы выбрали: \n----------------\n" +
            itemU + "\n" +
            itemF + "\n" +
            itemS;

        }
    }
}