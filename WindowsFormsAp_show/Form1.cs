using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAp_show
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int x, y, z;
            x = Convert.ToInt32(textBox1.Text);
            y = Convert.ToInt32(textBox2.Text);
            z = x + y;
            textBox3.Text = " العدد الاول= " + textBox1.Text + "\r\n" +
                " العدد الثاني= " + textBox2.Text + "\r\n" +
                " المجموع= " + z.ToString() + "\r\n";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(((e.KeyChar >= 48) && (e.KeyChar <= 57)) || (e.KeyChar == 8)))
            {
                e.Handled = true;
               // e.KeyChar = (char)0;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(((e.KeyChar >= 48) && (e.KeyChar <= 57)) || (e.KeyChar == 8)))
            {
                e.Handled = true;
               // e.KeyChar = (char)0;
            }
        }
    }
}
