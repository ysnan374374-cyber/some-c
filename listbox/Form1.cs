using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.Items.Add("+");
            listBox1.Items.Add("-");
            listBox1.Items.Add("*");
            listBox1.Items.Add("/");
            listBox1.SelectedIndex = 0;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z;
            x = Convert.ToDouble(textBox1.Text.Trim());
            y = Convert.ToDouble(textBox2.Text.Trim());
            string op = listBox1.SelectedItem.ToString().Trim();

            switch (op)
            {
                case "+":
                    z = x + y;
                    textBox3.Text = z.ToString();
                    break;

                case "-":
                    z = x - y;
                    textBox3.Text = z.ToString();
                    break;
                case "*":
                    z = x * y;
                    textBox3.Text = z.ToString();
                    break;
                case "/":
                    z = x / y;
                    textBox3.Text = z.ToString();
                    break;

            }


        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(((e.KeyChar >= 48) && (e.KeyChar <= 57)))&&(e.KeyChar!='\b') && (e.KeyChar != '.'))
            {
                e.Handled = true;

            }
            if (e.KeyChar == '.' && textBox1.Text.Contains("."))
            {
                e.Handled = true;
            }
        }
    }
}
