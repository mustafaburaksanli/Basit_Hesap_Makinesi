using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp9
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

        private void Form1_Load(object sender, EventArgs e)
        { 

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, sonuc;
            x=Convert.ToDouble(textBox1.Text);
            y=Convert.ToDouble(textBox2.Text);
            if(comboBox1.SelectedIndex==0)
            {
                sonuc = x + y;
            }
            else if(comboBox1.SelectedIndex==1)
            {
                sonuc = x - y;
            }
            else if (comboBox1.SelectedIndex==2)
            {
                sonuc = x * y;
            }
            else
            {
                sonuc = x / y;
            }
            label5.Text=sonuc.ToString();
        }
    }
}
