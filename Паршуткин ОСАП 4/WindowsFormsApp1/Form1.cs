using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        List<string> topics = new List<string>();
        public Form1()
        {
            InitializeComponent();

            topics.AddRange(new string[] { "Животные", "Продукты", "Праздники" });
            listBox1.Items.AddRange(topics.ToArray());

            for (int i = 1; i <= 10; i++)
                comboBox1.Items.Add(i);

            comboBox1.SelectedIndex = 0; 
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string newTopic = txtTopic.Text.Trim();

            if (string.IsNullOrEmpty(newTopic))
            {
                MessageBox.Show("Введите тему перед добавлением!");
                return;
            }

            topics.Add(newTopic);
            listBox1.Items.Add(newTopic);
            txtTopic.Clear();
        }

        private void btnDeleteMiddle_Click(object sender, EventArgs e)
        {
            if (topics.Count == 0)
            {
                MessageBox.Show("Список пуст!");
                return;
            }

            int middleIndex = topics.Count / 2;
            topics.RemoveAt(middleIndex);
            listBox1.Items.RemoveAt(middleIndex);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
