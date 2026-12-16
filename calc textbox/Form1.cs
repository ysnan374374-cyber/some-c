using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calc_textbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y,z;
            x = Convert.ToDouble(textBox1.Text.Trim());
            y = Convert.ToDouble(textBox2.Text.Trim());
            z = x + y;
            string op = textBox4.Text.Trim();
            switch (op)
            {
                case "+":
                    z = x + y;
                    textBox3.Text = Convert.ToString(z);
                    break;

                case "-":
                    z = x - y;
                    textBox3.Text = Convert.ToString(z);
                    break;
                case "*":
                    z = x * y;
                    textBox3.Text = Convert.ToString(z);
                    break;

                case "/":
                    z = x / y;
                    textBox3.Text = Convert.ToString(z);
                    break;

                default:
                    MessageBox.Show("eror in op ");
                    textBox1.Focus();
                    break;
            }

           // textBox3.Text = z.ToString();

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
