using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void UpdateSize()
        {
            UpdateTotalPrice();

            if (radioButton1Small.Checked)
            {
                label13Size.Text = "Small";
                return;
            }
            else if (radioButton2Med.Checked)
            {
                label13Size.Text = "Meduim";
                return;
            }
            else if (radioButton3Larg.Checked)
            {
                label13Size.Text = "Larg";
            }

        }
        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (radioButton1Thin.Checked)
            {
                label10Crust.Text = "Thin Crust";
                return;
            }
            else if (radioButton2Thik.Checked)
            {
                label10Crust.Text = "Thik Crust";
                return;
            }
        }
        void UpdateWhereToEat()
        {
            if (radioButton1EatIn.Checked)
            {
                label11Where.Text = "Eat In";
                return;
            }
            else if (radioButton2TakeOut.Checked)
            {
                label11Where.Text = "Eat Out";
                return;
            }
        }
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";
            if (checkBox1ECh.Checked)
            {
                sToppings = "Extra Chees";

            }
            if (checkBox2Mu.Checked)
            {
                sToppings += ", Mushrooms";
            }
            if (checkBox3To.Checked)
            {
                sToppings += ", Tomatoes";
            }
            if (checkBox4On.Checked)
            {
                sToppings += ", Onion";

            }
            if (checkBox5Oli.Checked)
            {
                sToppings += ", Olivers";
            }
            if (checkBox6GrPe.Checked)
            {
                sToppings += ", Green peppers";
            }
            if (sToppings == "")
            {
                sToppings = "No Toppings";
            }
            label10Toppings.Text = sToppings;
        }
        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateToppings();
            UpdateTotalPrice();
        }
        float GetSelectedSizePrice()
        {
            if (radioButton3Larg.Checked)
            {
                return Convert.ToSingle(radioButton3Larg.Tag);
            }
            else if (radioButton2Med.Checked)
            {
                return Convert.ToSingle(radioButton2Med.Tag);
            }
            else
            {
                return  Convert.ToSingle(radioButton1Small.Tag);
            }
        }
        float CulculateToppingsPrice()
        {
            float ToppingsPrice = 0;
            if (checkBox1ECh.Checked)
            {
                ToppingsPrice += Convert.ToSingle(checkBox1ECh.Tag);
            }
            if (checkBox2Mu.Checked)
            {
                ToppingsPrice += Convert.ToSingle(checkBox2Mu.Tag);

            }
            if (checkBox3To.Checked)
            {
                ToppingsPrice += Convert.ToSingle(checkBox3To.Tag);
            }
            if (checkBox4On.Checked)
            {
                ToppingsPrice += Convert.ToSingle(checkBox4On.Tag);
            }
            if (checkBox5Oli.Checked)
            {
                ToppingsPrice += Convert.ToSingle(checkBox5Oli.Tag);
            }
            if (checkBox6GrPe.Checked)
            {
                ToppingsPrice += Convert.ToSingle(checkBox6GrPe.Tag);

            }
            return ToppingsPrice;
        }
        float GetSelectedCrustPrice()
        {
            if (radioButton2Thik.Checked)
            {
                return Convert.ToSingle(radioButton2Thik.Tag);

            }
            else
            {
                return Convert.ToSingle(radioButton1Thin.Tag);

            }
        }
        float CaculateTotalPrice()
        {
            return GetSelectedSizePrice() + CulculateToppingsPrice() + GetSelectedCrustPrice();
        }
        void UpdateTotalPrice()
        {
            label12Price.Text = CaculateTotalPrice().ToString();
        }
        private void radioButton2Med_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        private void radioButton3Larg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        private void radioButton1Small_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }
        private void radioButton1Thin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }
        private void radioButton2Thik_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();

        }
        private void radioButton1EatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();

        }
        private void radioButton2TakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();

        }
        private void checkBox1ECh_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }
        private void checkBox2Mu_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }
        private void checkBox3To_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }
        private void checkBox4On_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }
        private void checkBox5Oli_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }
        private void checkBox6GrPe_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void button1Order_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                panel1Size.Enabled = false;
                panel2Crust.Enabled = false;
                panel3Toppings.Enabled = false; 
                panel4Where.Enabled = false;
            }

        }

        private void button2Reset_Click(object sender, EventArgs e)
        {   
            panel1Size.Enabled = true;
            panel2Crust.Enabled = true;
            panel3Toppings.Enabled = true;
            panel4Where.Enabled = true;
        }

        private void label12Price_Click(object sender, EventArgs e)
        {

        }

        private void panel1Size_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();
        }
    }
}