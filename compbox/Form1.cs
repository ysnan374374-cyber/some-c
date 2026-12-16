using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace compbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("+");
            comboBox1.Items.Add("-");
            comboBox1.Items.Add("*");
            comboBox1.Items.Add("/");
            comboBox1.Items.Add("**");
            comboBox1.SelectedIndex = 0;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z;
            x = Convert.ToDouble(textBox1.Text);
            y = Convert.ToDouble(textBox2.Text);
            string op = comboBox1.Text.Trim();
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

                case "**":
                    z = x * y;
                    textBox3.Text = z.ToString();
                    break;

                defult:
                    MessageBox.Show("يبنيري اختر عمليه حسابيه سوى تيري بك\n\r fuck you");
                    break;


            }

        }
    }
}
