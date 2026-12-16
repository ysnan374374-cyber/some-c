using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace learn_write
{
    public partial class Form1 : Form
    {
        int sec = 0;
        int errors = 0;
        bool started = false;
        string orginaltext = "the computer is useful";

        public Form1()
        {
            InitializeComponent();
        }

        private void txttyping_TextChanged(object sender, EventArgs e)
        {


            if (!started)
                return;

            errors = 0;

            string typed = txttyping.Text;

            for (int i = 0; i < typed.Length; i++)
            {
                if (i >= orginaltext.Length ||
                    typed[i] != orginaltext[i])
                {
                    errors++;
                }
            }

            int correct = typed.Length - errors;

            double accuracy = 0;

            if (typed.Length > 0)
            {
                accuracy = (double)correct / typed.Length * 100;
            }

            lberr.Text = "الأخطاء: " + errors;
            lbdk.Text = "الدقة: " + accuracy.ToString("0.00") + "%";

            double minutes = sec / 60.0;

            if (minutes > 0)
            {
                double speed = (typed.Length / 5.0) / minutes;

                lbsp.Text = "السرعة: " + speed.ToString("0.0") + " WPM";
            }

            if (typed == orginaltext)
            {
                timer1.Stop();

                started = false;

                txttyping.Enabled = false;

                MessageBox.Show(
                    "انتهى الاختبار بنجاح!",
                    "Typing Master"
                );
            }
        }

        private void btnstart_Click(object sender, EventArgs e)
        {
            sec = 0;
            errors = 0;
            txttyping.Clear();
            txttyping.Enabled = true;
            lbsent.Text = orginaltext;
            timer1.Start();
            started = true;
            txttyping.Focus();
        }

        private void btmrest_Click(object sender, EventArgs e)
        {
          
                timer1.Stop();

                sec = 0;
                errors = 0;
                started = false;

                txttyping.Clear();
                txttyping.Enabled = false;

                lbtime.Text = "الوقت: 0";
                lberr.Text = "الأخطاء: 0";
                lbdk.Text = "الدقة: 0%";
                lbsp.Text = "السرعة: 0";

               lbsent.Text = originalText;
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
          
            
                sec++;

                lbtime.Text = "الوقت: " + sec;

                double minutes = sec / 60.0;

                if (minutes > 0)
                {
                    double speed = (txttyping.Text.Length / 5.0) / minutes;

                    lbsp.Text = "السرعة: " + speed.ToString("0.0") + " WPM";
                }
            
        }
    }
}
