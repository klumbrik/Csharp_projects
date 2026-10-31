using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuForm
{
    public partial class Form1 : Form
    {
        // Данные студентов
        Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>()
        {
            {
                "Гр_1",
                new List<string>()
                {
                    "Иванов Иван - ivanov@mail.com",
                    "Петров Петр - petrov@mail.com",
                    "Сидоров Сергей - sidorov@mail.com"
                }
            },

            {
                "Гр_2",
                new List<string>()
                {
                    "Алексеева Анна - anna@mail.com",
                    "Кузнецов Кирилл - kirill@mail.com",
                    "Морозов Денис - denis@mail.com"
                }
            },

            {
                "Гр_3",
                new List<string>()
                {
                    "Семенова Мария - maria@mail.com",
                    "Орлов Максим - max@mail.com",
                    "Федоров Илья - ilya@mail.com"
                }
            }
        };

        public Form1()
        {
            InitializeComponent();
            CreateListBox();
        }

        private void CreateListBox()
        {
           
            // ListBox для вывода студентов
            ListBox listBox = new ListBox();
            listBox.Name = "studentsList";
            listBox.Top = 50;
            listBox.Left = 20;
            listBox.Width = 400;
            listBox.Height = 200;

            this.Controls.Add(listBox);
        }

        private void ShowGroup(string groupName)
        {
            ListBox listBox =
                this.Controls["studentsList"] as ListBox;

            listBox.Items.Clear();

            if (groups.ContainsKey(groupName))
            {
                foreach (string student in groups[groupName])
                {
                    listBox.Items.Add(student);
                }
            }
        }
        private void group1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowGroup("Гр_1");
        }

        private void group2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowGroup("Гр_2");
        }

        private void group3toolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowGroup("Гр_3");
        }
    }
}

