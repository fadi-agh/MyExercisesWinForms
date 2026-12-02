using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace WindowsFormsApp1
{
    public partial class frmManageEmployees : Form
    {
        
        int indexEmployeeToUpdate = -1;
        const string EmployeesFileName = "EmployeesFile.txt";
        const string Separator = "#//#";
        public class clsEmployeeOpject
        {

            public string AccountNumber { get; set; }
            public string Password { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public double Salary { get; set; }

        }
        public clsEmployeeOpject ConvertLineToEmployeeOpject(string Line)
        {
            string[] arrEmployeeInfo = Line.Split(new string[] { Separator }, StringSplitOptions.None);
            return new clsEmployeeOpject
            {
                AccountNumber = arrEmployeeInfo[0],
                Password = arrEmployeeInfo[1],
                FirstName = arrEmployeeInfo[2],
                LastName = arrEmployeeInfo[3],
                Email = arrEmployeeInfo[4],
                Phone = arrEmployeeInfo[5],
                Salary = Convert.ToDouble(arrEmployeeInfo[6])
            };
        }
        public string ConvertOpjectToline(clsEmployeeOpject EmployeeOpject)
        {
            return $"{EmployeeOpject.AccountNumber}{Separator}{EmployeeOpject.Password}{Separator}{EmployeeOpject.FirstName}{Separator}{EmployeeOpject.LastName}{Separator}{EmployeeOpject.Email}{Separator}{EmployeeOpject.Phone}{Separator}{EmployeeOpject.Salary}";
        }
        public List<clsEmployeeOpject> LoadDataFromFileToList()
        {
            List<clsEmployeeOpject> Opjects = new List<clsEmployeeOpject>();
            if (File.Exists(EmployeesFileName))
            {
                string[] lines = File.ReadAllLines(EmployeesFileName);
                foreach (string line in lines)
                {
                    if (!string.IsNullOrEmpty(line))
                    {
                        Opjects.Add(ConvertLineToEmployeeOpject(line));
                    }
                }
            }
            return Opjects;
        }
        public void SaveOpjectsInFile(List<clsEmployeeOpject> Opjects)
        {
            List<string> lines = new List<string>();
            foreach (var Opject in Opjects)
            {
                lines.Add(ConvertOpjectToline(Opject));
            }
            File.WriteAllLines(EmployeesFileName, lines);
        }
        public bool IsEmployeeExists(string AccountNumber, List<clsEmployeeOpject> Opjects)
        {
            return Opjects.Any(Employee => Employee.AccountNumber == AccountNumber);
        }


        public clsEmployeeOpject ReadNewEmployeeToAdd(double salary)
        {
            return new clsEmployeeOpject
            {
                AccountNumber = textBox1AddAccNum.Text.Trim(),
                Password = textBox6AddPass.Text,
                FirstName = textBox2AddFName.Text.Trim(),
                LastName = textBox5AddLName.Text.Trim(),
                Email = textBox2AddEm.Text.Trim(),
                Phone = textBox4AddPNum.Text.Trim(),
                Salary = salary
            };
        }

        public bool AddNewEmployee()
        {
            if (IsEmployeeExists(textBox1AddAccNum.Text, LoadDataFromFileToList()))
            {
                MessageBox.Show("Employee With Account Number " + textBox1AddAccNum.Text + " is Already Exists Please Enter Another Account Number", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!double.TryParse(textBox1AddSa.Text.Trim(), out double salary))
            {
                MessageBox.Show("Please enter a valid number for Salary (letters are not allowed).", "Invalid Salary", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1AddSa.Focus();
                return false;
            }

            clsEmployeeOpject ClientInfo = ReadNewEmployeeToAdd(salary);
            File.AppendAllText(EmployeesFileName, ConvertOpjectToline(ClientInfo) + Environment.NewLine);
            MessageBox.Show("ClientToUpdate Add Successed! ", "Successed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return true;
        }
        public ListViewItem WriteOnListView(clsEmployeeOpject EmployeeOpject,bool ClearList=false)
        {
            if(ClearList)
            {
                listView1.Items.Clear();
            }
            ListViewItem item = new ListViewItem(EmployeeOpject.AccountNumber);
            item.SubItems.Add(EmployeeOpject.Password);
            item.SubItems.Add(EmployeeOpject.FirstName);
            item.SubItems.Add(EmployeeOpject.LastName);
            item.SubItems.Add(EmployeeOpject.Email);
            item.SubItems.Add(EmployeeOpject.Phone);
            item.SubItems.Add(EmployeeOpject.Salary.ToString());
            listView1.Items.Add(item);
            return item;
        }
        public void ShowEmployees()
        {
            listView1.Items.Clear();
            List<clsEmployeeOpject> Opjects = LoadDataFromFileToList();
            foreach (var Client in Opjects)
            {

                WriteOnListView(Client);

                
            }
        }
        public bool SearchForEmployeeByAccountNumberAndDesPlayOnViewList(string AccountNumber)
        {
            List<clsEmployeeOpject> Opjects = LoadDataFromFileToList();
            if (IsEmployeeExists(AccountNumber, Opjects))
            {
                WriteOnListView(Opjects.FirstOrDefault(Employee => Employee.AccountNumber == AccountNumber), true);
                return true;
            }
            return false;
        }


        public void DeleteEmployee()
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please Select Employee First", "Wait!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string AccountNumber = listView1.SelectedItems[0].Text;

            List<clsEmployeeOpject> Opjects = LoadDataFromFileToList();
            int RemovedCount = Opjects.RemoveAll(Employee => Employee.AccountNumber == AccountNumber);

            if (RemovedCount > 0)
            {
                SaveOpjectsInFile(Opjects);
                listView1.Items.Remove(listView1.SelectedItems[0]);

                MessageBox.Show("Employee Delete Successed", "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        public clsEmployeeOpject ReadNewEmployeeToUpdate(string LocalAccountNumber)
        {

            return new clsEmployeeOpject
            {
                AccountNumber = LocalAccountNumber,
                Password = textBox4UPass.Text,
                FirstName = textBox6UFName.Text,
                LastName = textBox3ULName.Text,
                Email = textBox5UEm.Text,
                Phone = textBox2UPNum.Text,
                Salary = Convert.ToDouble(textBox1USa.Text),
            };


        }
        void SaveUpdate(List<clsEmployeeOpject> Opjects)
        {
            if (comboBox1.SelectedItem == null) return;

            string selectedAcc = comboBox1.SelectedItem.ToString();
            int index = Opjects.FindIndex(emp => emp.AccountNumber == selectedAcc);

            if (index == -1) return;

            if (!double.TryParse(textBox1USa.Text, out double salary))
            {
                MessageBox.Show("Please enter a valid salary.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsEmployeeOpject updated = ReadNewEmployeeToUpdate(selectedAcc);
            updated.Salary = salary;

            Opjects[index] = updated;
            SaveOpjectsInFile(Opjects);
            ClearTextBoxesUpdate();
            ShowEmployees();
            FillAccNumOfEmployeeInComboBox(Opjects);
        }
        void FillAccNumOfEmployeeInComboBox(List<clsEmployeeOpject> Opjects)
        {
            comboBox1.Items.Clear();
            foreach (var Employee in Opjects)
            {

                comboBox1.Items.Add(Employee.AccountNumber);

            }
        }
        void FillTextBoxesInEmployeeToUpdate(List<clsEmployeeOpject> Opjects)
        {
            if (comboBox1.SelectedItem == null) return;

            string selectedAcc = comboBox1.SelectedItem.ToString();
            clsEmployeeOpject EmployeeToUpdate = Opjects.FirstOrDefault(emp => emp.AccountNumber == selectedAcc);
            if (EmployeeToUpdate == null) return;

            textBox6UFName.Text = EmployeeToUpdate.FirstName;
            textBox3ULName.Text = EmployeeToUpdate.LastName;
            textBox4UPass.Text = EmployeeToUpdate.Password;
            textBox2UPNum.Text = EmployeeToUpdate.Phone;
            textBox5UEm.Text = EmployeeToUpdate.Email;
            textBox1USa.Text = EmployeeToUpdate.Salary.ToString();

            textBox6UFName.Enabled = textBox3ULName.Enabled = textBox4UPass.Enabled =
            textBox2UPNum.Enabled = textBox5UEm.Enabled = textBox1USa.Enabled = button1SaveUpdate.Enabled = true;
        }
        void UbdateEmployee(bool Save = false, bool fillComboBox = false, bool fillTextBoxes = false)
        {
            List<clsEmployeeOpject> Opjects = LoadDataFromFileToList();
            if(Save)
            {
                SaveUpdate(Opjects);
            }
            if(fillComboBox)
            {
                FillAccNumOfEmployeeInComboBox(Opjects);
            }
            if(fillTextBoxes)
            {
                FillTextBoxesInEmployeeToUpdate(Opjects);
            }
        }
        public void ClearTextBoxesAdd()
        {

            textBox1AddAccNum.Text = textBox1AddSa.Text = textBox6AddPass.Text
                           = textBox2AddFName.Text = textBox5AddLName.Text = textBox2AddEm.Text = textBox4AddPNum.Text = "";
        }

        public void ClearTextBoxesUpdate()
        {
            textBox6UFName.Enabled = textBox3ULName.Enabled = textBox4UPass.Enabled =
             textBox2UPNum.Enabled = textBox5UEm.Enabled = textBox1USa.Enabled = button1SaveUpdate.Enabled = false;
            textBox6UFName.Text = textBox3ULName.Text = textBox4UPass.Text =
             textBox2UPNum.Text = textBox5UEm.Text = textBox1USa.Text = "";
            indexEmployeeToUpdate = -1;
        }

        public frmManageEmployees()
        {
            InitializeComponent();
        }
        private void button1CAddSave_Click_1(object sender, EventArgs e)
        {
            if (AddNewEmployee())
            {
                ClearTextBoxesAdd();
                ShowEmployees();
                UbdateEmployee(false, true);
            }
        }

        private void textBox1Add_MouseClick(object sender, MouseEventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Tag != null && tb.Text == tb.Tag.ToString())
            {
                tb.Clear();
                tb.ForeColor = Color.Black;

            }
        }
        void ValidateText(TextBox txt, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                txt.Focus();
                errorProvider1.SetError(txt, txt.Tag + " name should have a value");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }

        }
        private void frmManageEmployee_Load(object sender, EventArgs e)
        {
            ShowEmployees();
            UbdateEmployee(false,true);
        }

        private void textBox1Add_Leave(object sender, EventArgs e)
        {
            
            if (((TextBox)sender).Text =="")
            {
                ((TextBox)sender).Text= ((TextBox)sender).Tag.ToString();
                ((TextBox)sender).ForeColor = Color.Gray;
            }
        }

        private void textBox1Search_TextChanged(object sender, EventArgs e)
        {
            if(!SearchForEmployeeByAccountNumberAndDesPlayOnViewList(((TextBox)sender).Text))
            {
                ShowEmployees();
            }
        }

        private void button1Delete_Click(object sender, EventArgs e)
        {
            DeleteEmployee();
            UbdateEmployee(false, true);

        }


        private void button1SaveUpdate_Click(object sender, EventArgs e)
        {
            UbdateEmployee(true);

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UbdateEmployee(false,false,true);
        }

        private void TextBox1_Validating(object sender, CancelEventArgs e)
        {
            ValidateText((TextBox)sender, e);

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1AddSa_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2AddEm_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2AddFName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}