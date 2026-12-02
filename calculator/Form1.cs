using System;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string FNum = "";
        string SNum = "";
        enOperationType OperationType = enOperationType.None;

        public enum enOperationType { None, Add, Sub, Mult, Divied, Pow }

        string ConvertOperationFromEnumToSignal(enOperationType opType)
        {
            switch (opType)
            {
                case enOperationType.Add:
                    return "+";
                case enOperationType.Sub:
                    return "-";
                case enOperationType.Mult:
                    return "*";
                case enOperationType.Divied:
                    return "/";
                case enOperationType.Pow:
                    return "^";
                default:
                    return "";
            }
        }

        bool TryCalculate(enOperationType opType, out double result, out string errorMessage)
        {
            result = 0;
            errorMessage = "";

            if (!double.TryParse(FNum, out double dFNum))
            {
                errorMessage = "Invalid first number.";
                return false;
            }

            if (opType == enOperationType.None)
            {
                result = dFNum;
                return true;
            }

            if (!double.TryParse(SNum, out double dSNum))
            {
                errorMessage = "Invalid second number.";
                return false;
            }

            switch (opType)
            {
                case enOperationType.Add:
                    result = dFNum + dSNum;
                    return true;

                case enOperationType.Sub:
                    result = dFNum - dSNum;
                    return true;

                case enOperationType.Mult:
                    result = dFNum * dSNum;
                    return true;

                case enOperationType.Divied:
                    if (dSNum == 0)
                    {
                        errorMessage = "Cannot divide by zero.";
                        return false;
                    }
                    result = dFNum / dSNum;
                    return true;

                case enOperationType.Pow:
                    result = Math.Pow(dFNum, dSNum);
                    return true;

                default:
                    result = dFNum;
                    return true;
            }
        }

        void SelectNum(Button btn)
        {
            if (btn.Tag == null) return;

            string digit = btn.Tag.ToString();
            if (OperationType == enOperationType.None)
            {
                FNum += digit;
            }
            else
            {
                SNum += digit;
            }

            textBoxResultSc.Text += digit;
        }

        void OperationsOnButton(enOperationType newOperationType)
        {
            if (string.IsNullOrEmpty(FNum))
                return;

            if (!string.IsNullOrEmpty(SNum))
            {
                if (!TryCalculate(OperationType, out double partialResult, out string error))
                {
                    MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                FNum = partialResult.ToString();
                SNum = "";
                OperationType = newOperationType;
                textBoxResultSc.Text = FNum + ConvertOperationFromEnumToSignal(OperationType);
                return;
            }

            if (OperationType != enOperationType.None && textBoxResultSc.Text.Length > 0)
            {
                string oldSignal = ConvertOperationFromEnumToSignal(OperationType);
                if (!string.IsNullOrEmpty(oldSignal) && textBoxResultSc.Text.EndsWith(oldSignal))
                {
                    textBoxResultSc.Text = textBoxResultSc.Text.Substring(0, textBoxResultSc.Text.Length - oldSignal.Length);
                }
            }

            OperationType = newOperationType;
            textBoxResultSc.Text += ConvertOperationFromEnumToSignal(OperationType);
        }

        void ClearScreen()
        {
            FNum = "";
            SNum = "";
            textBoxResultSc.Text = "";
            textBoxOperationSc.Text = "";
            OperationType = enOperationType.None;
        }

        void BackSpace()
        {
            if (textBoxResultSc.Text.Length > 0)
            {
                textBoxResultSc.Text = textBoxResultSc.Text.Remove(textBoxResultSc.Text.Length - 1, 1);
            }

            if (OperationType != enOperationType.None)
            {
                if (SNum.Length > 0)
                {
                    SNum = SNum.Remove(SNum.Length - 1, 1);
                }
                else
                {
                    OperationType = enOperationType.None;
                }
            }
            else if (FNum.Length > 0)
            {
                FNum = FNum.Remove(FNum.Length - 1, 1);
            }
        }

        void ResultOnScreen()
        {
            if (!string.IsNullOrEmpty(FNum) && !string.IsNullOrEmpty(SNum) && OperationType != enOperationType.None)
            {
                if (!TryCalculate(OperationType, out double calcResult, out string error))
                {
                    MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fullExpression = textBoxResultSc.Text;
                FNum = calcResult.ToString();
                textBoxOperationSc.Text += fullExpression + "=" + FNum + Environment.NewLine;
                textBoxResultSc.Text = FNum;
                OperationType = enOperationType.None;
                SNum = "";
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            SelectNum((Button)sender);
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            OperationsOnButton(enOperationType.Divied);
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            OperationsOnButton(enOperationType.Add);
        }

        private void buttonSub_Click(object sender, EventArgs e)
        {
            OperationsOnButton(enOperationType.Sub);
        }

        private void buttonMult_Click(object sender, EventArgs e)
        {
            OperationsOnButton(enOperationType.Mult);
        }

        private void buttonPow_Click(object sender, EventArgs e)
        {
            OperationsOnButton(enOperationType.Pow);
        }

        private void buttonPi_Click(object sender, EventArgs e)
        {
            string piValue = Math.PI.ToString();

            if (OperationType == enOperationType.None)
            {
                FNum = piValue;
                textBoxResultSc.Text = piValue;
            }
            else
            {
                SNum = piValue;
                textBoxResultSc.Text += piValue;
            }
        }

        private void buttonResoult_Click(object sender, EventArgs e)
        {
            ResultOnScreen();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearScreen();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            BackSpace();
        }
    }
}