using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyFirstWinFormsProject
{
    public partial class frmExam : Form
    {
        public frmExam()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text == "" || short.Parse(maskedTextBox1.Text) < 0 || short.Parse(maskedTextBox1.Text) > 100 || maskedTextBox1.Text == "")
            {
                MessageBox.Show("Please Enter Number Between 0 To 100");
                return;
            }
            label1Mark.Text = Math.Ceiling((59.1 - short.Parse(maskedTextBox1.Text) * 0.25) / 0.75).ToString();
            label2MarkWithHelp.Text = Math.Ceiling((57.1 - short.Parse(maskedTextBox1.Text) * 0.25) / 0.75).ToString();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmExam_Load(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            
        }
    }
}
