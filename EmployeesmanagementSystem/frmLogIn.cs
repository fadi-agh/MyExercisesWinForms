using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.frmManageEmployees;

namespace WindowsFormsApp1
{
    public partial class frmLogIn : Form
    {
        public frmLogIn()
        {
            InitializeComponent();
            
        }
        
        bool CheckPasswordAndAccNum(string AccountNumber, string Password)
        {
            frmManageEmployees Employee = new frmManageEmployees();
            List<clsEmployeeOpject> Opjects = Employee.LoadDataFromFileToList();
            return (Opjects.Any(e => e.AccountNumber == AccountNumber && e.Password == Password));

        }

        private void button1Loging_Click(object sender, EventArgs e)
        {
            if (CheckPasswordAndAccNum(textBox1AccNum.Text, textBox2Password.Text))
            {
                Form frm = new frmManageEmployees();
                frm.ShowDialog();
            }
        }

        private void label3_Click(object sender, MouseEventArgs e)
        {
            this.Close();
        }

        private void textBox1PassAndAcc_MouseClick(object sender, MouseEventArgs e)
        {
            if (((TextBox)sender).Tag != null && ((TextBox)sender).Text == ((TextBox)sender).Tag.ToString())
            {
                ((TextBox)sender).Clear();
                if (((TextBox)sender) == textBox2Password)
                {
                    ((TextBox)sender).PasswordChar = '*';
                }
                ((TextBox)sender).ForeColor = Color.Black;

            }
        }

        private void textBox1PassAndAcc_Leave(object sender, EventArgs e)
        {
            if(((TextBox)sender).Text == "")
            {
                ((TextBox)sender).Text = ((TextBox)sender).Tag.ToString();
               ((TextBox)sender).ForeColor = Color.Gray;
                ((TextBox)sender).PasswordChar ='\0' ;
            }
        }
    }
}
