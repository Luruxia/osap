using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form2 : Form
    {
    
        public Form2(string data10, string data20, string text)
        {
            InitializeComponent();
            ShowResults(data10, data20, text);
        }

        private void ShowResults(string data10, string data20, string text)
        {
         
            this.Text = "Результаты выбора";
            this.Size = new Size(500, 400);

          
            Label title = new Label();
            title.Text = "ВЫ ВЫБРАЛИ:";
            title.Font = new Font("Arial", 16, FontStyle.Bold);
            title.Location = new Point(150, 20);
            title.Size = new Size(200, 30);
            this.Controls.Add(title);

        
            Label result10 = new Label();
            result10.Text = "Из 10 элементов: " + data10;
            result10.Font = new Font("Arial", 12);
            result10.Location = new Point(50, 70);
            result10.Size = new Size(400, 30);
            this.Controls.Add(result10);

       
            Label result20 = new Label();
            result20.Text = "Из 20 элементов: " + data20;
            result20.Font = new Font("Arial", 12);
            result20.Location = new Point(50, 110);
            result20.Size = new Size(400, 30);
            this.Controls.Add(result20);

         
            Label textLabel = new Label();
            textLabel.Text = "Текст:";
            textLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            textLabel.Location = new Point(50, 150);
            textLabel.Size = new Size(100, 30);
            this.Controls.Add(textLabel);

           
            TextBox textBox = new TextBox();
            textBox.Text = text;
            textBox.Location = new Point(50, 180);
            textBox.Size = new Size(400, 150);
            textBox.Multiline = true;
            textBox.ReadOnly = true;
            textBox.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(textBox);

     
            Button closeButton = new Button();
            closeButton.Text = "Закрыть";
            closeButton.Location = new Point(200, 340);
            closeButton.Size = new Size(100, 30);
            closeButton.Click += (s, e) => this.Close();
            this.Controls.Add(closeButton);
        }
    }
}