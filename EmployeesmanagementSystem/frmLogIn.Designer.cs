using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp1
{
    partial class frmLogIn
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox2Password = new System.Windows.Forms.TextBox();
            this.textBox1AccNum = new System.Windows.Forms.TextBox();
            this.button1Loging = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Font = new System.Drawing.Font("Gill Sans Ultra Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(22, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 42);
            this.label3.TabIndex = 5;
            this.label3.Text = "X";
            this.label3.MouseClick += new System.Windows.Forms.MouseEventHandler(this.label3_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Location = new System.Drawing.Point(0, -1);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(370, 864);
            this.panel2.TabIndex = 9;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.aa;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(98, 51);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(160, 144);
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.panel1);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(369, -1);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1586, 864);
            this.panel3.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(255, 152);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 38);
            this.label1.TabIndex = 8;
            this.label1.Text = "Log into your Account";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panel1.Controls.Add(this.textBox2Password);
            this.panel1.Controls.Add(this.textBox1AccNum);
            this.panel1.Controls.Add(this.button1Loging);
            this.panel1.Location = new System.Drawing.Point(246, 171);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(456, 234);
            this.panel1.TabIndex = 7;
            // 
            // textBox2Password
            // 
            this.textBox2Password.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox2Password.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox2Password.ForeColor = System.Drawing.Color.Gray;
            this.textBox2Password.Location = new System.Drawing.Point(34, 91);
            this.textBox2Password.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox2Password.Multiline = true;
            this.textBox2Password.Name = "textBox2Password";
            this.textBox2Password.Size = new System.Drawing.Size(391, 38);
            this.textBox2Password.TabIndex = 2;
            this.textBox2Password.Tag = "Password";
            this.textBox2Password.Text = "Password";
            this.textBox2Password.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox1PassAndAcc_MouseClick);
            this.textBox2Password.Leave += new System.EventHandler(this.textBox1PassAndAcc_Leave);
            // 
            // textBox1AccNum
            // 
            this.textBox1AccNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox1AccNum.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox1AccNum.ForeColor = System.Drawing.Color.Gray;
            this.textBox1AccNum.Location = new System.Drawing.Point(34, 33);
            this.textBox1AccNum.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.textBox1AccNum.Multiline = true;
            this.textBox1AccNum.Name = "textBox1AccNum";
            this.textBox1AccNum.Size = new System.Drawing.Size(391, 38);
            this.textBox1AccNum.TabIndex = 1;
            this.textBox1AccNum.Tag = "Account Number";
            this.textBox1AccNum.Text = "Account Number";
            this.textBox1AccNum.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox1PassAndAcc_MouseClick);
            this.textBox1AccNum.Leave += new System.EventHandler(this.textBox1PassAndAcc_Leave);
            // 
            // button1Loging
            // 
            this.button1Loging.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1Loging.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1Loging.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.button1Loging.Location = new System.Drawing.Point(35, 161);
            this.button1Loging.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1Loging.Name = "button1Loging";
            this.button1Loging.Size = new System.Drawing.Size(389, 43);
            this.button1Loging.TabIndex = 0;
            this.button1Loging.Text = "Log In";
            this.button1Loging.UseVisualStyleBackColor = false;
            this.button1Loging.Click += new System.EventHandler(this.button1Loging_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(14, 10);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(343, 38);
            this.label2.TabIndex = 13;
            this.label2.Text = "Employees management";
            // 
            // frmLogIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmLogIn";
            this.Text = "Form1";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Label label3;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Panel panel3;
        private Label label1;
        private Panel panel1;
        private TextBox textBox2Password;
        private TextBox textBox1AccNum;
        private Button button1Loging;
        private PictureBox pictureBox2;
        private Label label2;
    }
}
