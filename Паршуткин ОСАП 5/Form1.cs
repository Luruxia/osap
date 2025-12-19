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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selected10 = "Не выбрано";
            string selected20 = "Не выбрано";
            string userText = "";

       
            for (int i = 0; i < tabControl1.TabPages.Count; i++)
            {
                TabPage tab = tabControl1.TabPages[i];
                string tabText = tab.Text.ToLower();

              
                if (tabText.Contains("10") || tabText.Contains("перв") || i == 0)
                {
                    
                    foreach (Control c in tab.Controls)
                    {
                        if (c is GroupBox gb)
                        {
                            
                            foreach (Control inner in gb.Controls)
                            {
                                if (inner is RadioButton rb && rb.Checked)
                                {
                                    selected10 = rb.Text;
                                    break;
                                }
                            }
                        }
                    }
                }
                 
                else if (tabText.Contains("20") || tabText.Contains("втор") || i == 1)
                {
                  
                    foreach (Control c in tab.Controls)
                    {
                        if (c is GroupBox gb)
                        {
                            
                            foreach (Control inner in gb.Controls)
                            {
                                if (inner is RadioButton rb && rb.Checked)
                                {
                                    selected20 = rb.Text;
                                    break;
                                }
                            }
                        }
                    }
                }
            
                else if (tabText.Contains("текст") || i == 2)
                {
                  
                    foreach (Control c in tab.Controls)
                    {
                        if (c is TextBox tb)
                        {
                            userText = tb.Text;
                            break;
                        }
                    }
                }
            }

          
            if (string.IsNullOrWhiteSpace(userText))
            {
                MessageBox.Show("Введите текст на третьей вкладке!");
                return;
            }

         
            Form2 form2 = new Form2(selected10, selected20, userText);
            form2.Show();
        }
    }
}