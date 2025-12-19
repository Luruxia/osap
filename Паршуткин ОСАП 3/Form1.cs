using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp12
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void chbMilk_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
           
            string order = "";
            if (chbmilk.Checked)
                order += chbmilk.Text + ", ";
            if (chbmango.Checked)
                order += chbmango.Text + ", ";
            if (chbbutter.Checked)
                order += chbbutter.Text + ", ";
            if (chbjelly.Checked)
                order += chbjelly.Text + ", ";
            if (chbcarrot.Checked)
                order += chbcarrot.Text + ", ";

          
            if (rbnMessage.Checked == true)
            {
                MessageBox.Show(order);
            }
            else if (rbnText.Checked == true)
            {
                lblorder.Text = order;
            }
            else
            {
                lblorder.Text = "Пожалуйста, выберите один из вариантов выше";
            }
        }
    }
}
