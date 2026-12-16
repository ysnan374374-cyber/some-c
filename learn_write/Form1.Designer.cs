namespace learn_write
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbtitle = new System.Windows.Forms.Label();
            this.lbtext = new System.Windows.Forms.Label();
            this.lbsent = new System.Windows.Forms.Label();
            this.txttyping = new System.Windows.Forms.TextBox();
            this.btnstart = new System.Windows.Forms.Button();
            this.btmrest = new System.Windows.Forms.Button();
            this.lbdk = new System.Windows.Forms.Label();
            this.lberr = new System.Windows.Forms.Label();
            this.lbsp = new System.Windows.Forms.Label();
            this.lbtime = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lbtitle
            // 
            this.lbtitle.AutoSize = true;
            this.lbtitle.Location = new System.Drawing.Point(429, 9);
            this.lbtitle.Name = "lbtitle";
            this.lbtitle.Size = new System.Drawing.Size(104, 20);
            this.lbtitle.TabIndex = 0;
            this.lbtitle.Text = "typing master";
            // 
            // lbtext
            // 
            this.lbtext.AutoSize = true;
            this.lbtext.Location = new System.Drawing.Point(834, 21);
            this.lbtext.Name = "lbtext";
            this.lbtext.Size = new System.Drawing.Size(97, 20);
            this.lbtext.TabIndex = 1;
            this.lbtext.Text = "اكتب النص التالي";
            // 
            // lbsent
            // 
            this.lbsent.AutoSize = true;
            this.lbsent.Location = new System.Drawing.Point(618, 21);
            this.lbsent.Name = "lbsent";
            this.lbsent.Size = new System.Drawing.Size(165, 20);
            this.lbsent.TabIndex = 2;
            this.lbsent.Text = "the computer is useful";
            // 
            // txttyping
            // 
            this.txttyping.Location = new System.Drawing.Point(348, 88);
            this.txttyping.Multiline = true;
            this.txttyping.Name = "txttyping";
            this.txttyping.Size = new System.Drawing.Size(648, 136);
            this.txttyping.TabIndex = 3;
            this.txttyping.TextChanged += new System.EventHandler(this.txttyping_TextChanged);
            // 
            // btnstart
            // 
            this.btnstart.Location = new System.Drawing.Point(744, 245);
            this.btnstart.Name = "btnstart";
            this.btnstart.Size = new System.Drawing.Size(178, 56);
            this.btnstart.TabIndex = 4;
            this.btnstart.Text = "ابدا الاختبار ";
            this.btnstart.UseVisualStyleBackColor = true;
            this.btnstart.Click += new System.EventHandler(this.btnstart_Click);
            // 
            // btmrest
            // 
            this.btmrest.Location = new System.Drawing.Point(387, 245);
            this.btmrest.Name = "btmrest";
            this.btmrest.Size = new System.Drawing.Size(178, 56);
            this.btmrest.TabIndex = 5;
            this.btmrest.Text = "اعد المحاوله";
            this.btmrest.UseVisualStyleBackColor = true;
            this.btmrest.Click += new System.EventHandler(this.btmrest_Click);
            // 
            // lbdk
            // 
            this.lbdk.AutoSize = true;
            this.lbdk.Location = new System.Drawing.Point(28, 113);
            this.lbdk.Name = "lbdk";
            this.lbdk.Size = new System.Drawing.Size(26, 20);
            this.lbdk.TabIndex = 6;
            this.lbdk.Text = "dk";
            // 
            // lberr
            // 
            this.lberr.AutoSize = true;
            this.lberr.Location = new System.Drawing.Point(28, 159);
            this.lberr.Name = "lberr";
            this.lberr.Size = new System.Drawing.Size(54, 20);
            this.lberr.TabIndex = 7;
            this.lberr.Text = "الاخطاء ";
            // 
            // lbsp
            // 
            this.lbsp.AutoSize = true;
            this.lbsp.Location = new System.Drawing.Point(28, 204);
            this.lbsp.Name = "lbsp";
            this.lbsp.Size = new System.Drawing.Size(53, 20);
            this.lbsp.TabIndex = 8;
            this.lbsp.Text = "speed";
            // 
            // lbtime
            // 
            this.lbtime.AutoSize = true;
            this.lbtime.Location = new System.Drawing.Point(28, 245);
            this.lbtime.Name = "lbtime";
            this.lbtime.Size = new System.Drawing.Size(39, 20);
            this.lbtime.TabIndex = 9;
            this.lbtime.Text = "time";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 698);
            this.Controls.Add(this.lbtime);
            this.Controls.Add(this.lbsp);
            this.Controls.Add(this.lberr);
            this.Controls.Add(this.lbdk);
            this.Controls.Add(this.btmrest);
            this.Controls.Add(this.btnstart);
            this.Controls.Add(this.txttyping);
            this.Controls.Add(this.lbsent);
            this.Controls.Add(this.lbtext);
            this.Controls.Add(this.lbtitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbtitle;
        private System.Windows.Forms.Label lbtext;
        private System.Windows.Forms.Label lbsent;
        private System.Windows.Forms.TextBox txttyping;
        private System.Windows.Forms.Button btnstart;
        private System.Windows.Forms.Button btmrest;
        private System.Windows.Forms.Label lbdk;
        private System.Windows.Forms.Label lberr;
        private System.Windows.Forms.Label lbsp;
        private System.Windows.Forms.Label lbtime;
        private System.Windows.Forms.Timer timer1;
    }
}

