using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        byte MovesCount=0;
        
        bool IsThereWinner(Button btn1, Button btn2, Button btn3)
        {
            
            if (btn1.Tag == btn2.Tag && btn2.Tag == btn3.Tag && btn3.Tag.ToString() != "?")
            {
                
                btn1.BackColor = Color.DarkSlateGray;
                btn2.BackColor = Color.DarkSlateGray;
                btn3.BackColor = Color.DarkSlateGray;
                if (btn1.Tag.ToString() == "X")
                {
                    labelWinner.Tag = "Player1";
                    labelWinner.Text = "Player1";
                }
                else
                {
                    labelWinner.Tag = "Player2";
                    labelWinner.Text = "Player2";

                }
                EndGame();
                return true;

            }
            else
            {
                
                return false;
            }
        }
        void ChangeTurn(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                MovesCount++;
                if (labelTurn.Tag.ToString() == "Player1")
                {
                    btn.Tag = "X";
                    btn.BackgroundImage = Resources.X;
                    labelTurn.Tag = "Player2";
                    labelTurn.Text = "Player2";
                }
                else
                {
                    btn.Tag = "O";
                    btn.BackgroundImage = Resources.O;
                    labelTurn.Tag = "Player1";
                    labelTurn.Text = "Player1";

                }
                AllResult();
            }
        }
        void AllResult()
        {

           if( IsThereWinner(button1, button2, button3))
            {
            }
            else if (IsThereWinner(button4, button5, button6))
            {

            }
            else if  (IsThereWinner(button7, button8, button9))
            {

            }
            else if(IsThereWinner(button1, button5, button9))
            {

            }
           else if (IsThereWinner(button3, button5, button7))
            {

            }
           else if (IsThereWinner(button1, button4, button7))
            {

            }
           else if (IsThereWinner(button2, button5, button8))
            {

            }
           else if (IsThereWinner(button3, button6, button9))
            {

            }
            else
            {
                if (MovesCount == 9)
                {
                    labelWinner.Tag = "Draw";
                    labelWinner.Text = "Draw";
                    EndGame();
                }
            }
        }
        void EndGame()
        {
            string Message = (labelWinner.Tag.ToString() == "Draw") ? "ing!" : " Wins!";
            button1.Enabled = button2.Enabled = button3.Enabled = button4.Enabled = button5.Enabled = button6.Enabled = button7.Enabled = button8.Enabled = button9.Enabled = false;
            if (MessageBox.Show(labelWinner.Tag + Message+"\nDo you want to restart and play again ?", "Succeed",MessageBoxButtons.YesNo)==DialogResult.Yes)
            {
                RestartGame();
            }
        }
        void ResetButton(Button btn)
        {
            btn.Enabled = true;
            btn.Tag = "?";
            btn.BackgroundImage =Resources.question_mark_96;
            btn.BackColor = Color.Black;
        }
        void RestartGame()
        {
            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);
            labelTurn.Tag = "Player1";
            labelTurn.Text = "Player1";
            labelWinner.Tag= null;
            labelWinner.Text= "In Progress";
            MovesCount = 0;
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color White = Color.White;
            Pen pen = new Pen(White);
            pen.Width = 10;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(pen, 300, 150, 550, 150);
            e.Graphics.DrawLine(pen, 300, 250, 550, 250);
            e.Graphics.DrawLine(pen, 380, 70, 380, 330);
            e.Graphics.DrawLine(pen, 470, 70, 470, 330);

        }

        private void button_Click(object sender, EventArgs e)
        {
            ChangeTurn((Button)sender);
        }
        private void buttonRestart_Click(object sender, EventArgs e)
        {
            RestartGame();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

    }
}
