namespace WindowsFormsApp1
{
    partial class frmManageEmployees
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button1Delete = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.textBox1CSearchToFind = new System.Windows.Forms.TextBox();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1AccNum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2Pass = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3FName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4LName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5Em = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6PNum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7Sa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.textBox1AddSa = new System.Windows.Forms.TextBox();
            this.button1AddSave = new System.Windows.Forms.Button();
            this.textBox4AddPNum = new System.Windows.Forms.TextBox();
            this.textBox5AddLName = new System.Windows.Forms.TextBox();
            this.textBox6AddPass = new System.Windows.Forms.TextBox();
            this.textBox2AddEm = new System.Windows.Forms.TextBox();
            this.textBox2AddFName = new System.Windows.Forms.TextBox();
            this.textBox1AddAccNum = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1USa = new System.Windows.Forms.TextBox();
            this.button1SaveUpdate = new System.Windows.Forms.Button();
            this.textBox2UPNum = new System.Windows.Forms.TextBox();
            this.textBox3ULName = new System.Windows.Forms.TextBox();
            this.textBox4UPass = new System.Windows.Forms.TextBox();
            this.textBox5UEm = new System.Windows.Forms.TextBox();
            this.textBox6UFName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(-2, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1084, 651);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.button1Delete);
            this.tabPage1.Controls.Add(this.pictureBox4);
            this.tabPage1.Controls.Add(this.textBox1CSearchToFind);
            this.tabPage1.Controls.Add(this.listView1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.pictureBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage1.Size = new System.Drawing.Size(1076, 622);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Show Employees";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // button1Delete
            // 
            this.button1Delete.Font = new System.Drawing.Font("Tahoma", 14F);
            this.button1Delete.Location = new System.Drawing.Point(818, 130);
            this.button1Delete.Name = "button1Delete";
            this.button1Delete.Size = new System.Drawing.Size(119, 36);
            this.button1Delete.TabIndex = 17;
            this.button1Delete.Text = "Delete Client";
            this.button1Delete.UseVisualStyleBackColor = true;
            this.button1Delete.Click += new System.EventHandler(this.button1Delete_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox4.Image = global::WindowsFormsApp1.Properties.Resources.icons8_search_50;
            this.pictureBox4.Location = new System.Drawing.Point(328, 130);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(28, 28);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 16;
            this.pictureBox4.TabStop = false;
            // 
            // textBox1CSearchToFind
            // 
            this.textBox1CSearchToFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox1CSearchToFind.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textBox1CSearchToFind.Font = new System.Drawing.Font("Tahoma", 14F);
            this.textBox1CSearchToFind.ForeColor = System.Drawing.Color.Gray;
            this.textBox1CSearchToFind.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.textBox1CSearchToFind.Location = new System.Drawing.Point(24, 124);
            this.textBox1CSearchToFind.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox1CSearchToFind.Name = "textBox1CSearchToFind";
            this.textBox1CSearchToFind.Size = new System.Drawing.Size(340, 36);
            this.textBox1CSearchToFind.TabIndex = 15;
            this.textBox1CSearchToFind.Tag = "Search By Account Number";
            this.textBox1CSearchToFind.Text = "Search By Account Number";
            this.textBox1CSearchToFind.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox1Add_MouseClick);
            this.textBox1CSearchToFind.TextChanged += new System.EventHandler(this.textBox1Search_TextChanged);
            // 
            // listView1
            // 
            this.listView1.Alignment = System.Windows.Forms.ListViewAlignment.Default;
            this.listView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1AccNum,
            this.columnHeader2Pass,
            this.columnHeader3FName,
            this.columnHeader4LName,
            this.columnHeader5Em,
            this.columnHeader6PNum,
            this.columnHeader7Sa});
            this.listView1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.listView1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(24, 244);
            this.listView1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1013, 349);
            this.listView1.TabIndex = 14;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1AccNum
            // 
            this.columnHeader1AccNum.Text = "Acc Num";
            this.columnHeader1AccNum.Width = 100;
            // 
            // columnHeader2Pass
            // 
            this.columnHeader2Pass.Text = "Password";
            this.columnHeader2Pass.Width = 100;
            // 
            // columnHeader3FName
            // 
            this.columnHeader3FName.Text = "F-Name";
            this.columnHeader3FName.Width = 100;
            // 
            // columnHeader4LName
            // 
            this.columnHeader4LName.Text = "L-Name";
            this.columnHeader4LName.Width = 120;
            // 
            // columnHeader5Em
            // 
            this.columnHeader5Em.Text = "Email";
            this.columnHeader5Em.Width = 200;
            // 
            // columnHeader6PNum
            // 
            this.columnHeader6PNum.Text = "Phone Num";
            this.columnHeader6PNum.Width = 152;
            // 
            // columnHeader7Sa
            // 
            this.columnHeader7Sa.Text = "Salary";
            this.columnHeader7Sa.Width = 100;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(332, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(343, 38);
            this.label1.TabIndex = 12;
            this.label1.Text = "Employees management";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.aa;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(411, 68);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(160, 144);
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.textBox1AddSa);
            this.tabPage2.Controls.Add(this.button1AddSave);
            this.tabPage2.Controls.Add(this.textBox4AddPNum);
            this.tabPage2.Controls.Add(this.textBox5AddLName);
            this.tabPage2.Controls.Add(this.textBox6AddPass);
            this.tabPage2.Controls.Add(this.textBox2AddEm);
            this.tabPage2.Controls.Add(this.textBox2AddFName);
            this.tabPage2.Controls.Add(this.textBox1AddAccNum);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.pictureBox2);
            this.tabPage2.Font = new System.Drawing.Font("Tahoma", 10F);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage2.Size = new System.Drawing.Size(1076, 622);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Add New Employee";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label16.Location = new System.Drawing.Point(524, 231);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(148, 24);
            this.label16.TabIndex = 54;
            this.label16.Text = "Phone Number:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label10.Location = new System.Drawing.Point(66, 231);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(163, 24);
            this.label10.TabIndex = 53;
            this.label10.Text = "Account Number:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label11.Location = new System.Drawing.Point(524, 305);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 24);
            this.label11.TabIndex = 52;
            this.label11.Text = "Last Name:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label12.Location = new System.Drawing.Point(66, 379);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 24);
            this.label12.TabIndex = 51;
            this.label12.Text = "Email:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label13.Location = new System.Drawing.Point(66, 453);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(72, 24);
            this.label13.TabIndex = 48;
            this.label13.Text = "Salary:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label14.Location = new System.Drawing.Point(66, 305);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(113, 24);
            this.label14.TabIndex = 50;
            this.label14.Text = "First Name:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label15.Location = new System.Drawing.Point(524, 379);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(101, 24);
            this.label15.TabIndex = 49;
            this.label15.Text = "Password:";
            // 
            // textBox1AddSa
            // 
            this.textBox1AddSa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox1AddSa.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox1AddSa.ForeColor = System.Drawing.Color.Gray;
            this.textBox1AddSa.Location = new System.Drawing.Point(52, 485);
            this.textBox1AddSa.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox1AddSa.Multiline = true;
            this.textBox1AddSa.Name = "textBox1AddSa";
            this.textBox1AddSa.Size = new System.Drawing.Size(391, 38);
            this.textBox1AddSa.TabIndex = 33;
            this.textBox1AddSa.Tag = "Salary";
            this.textBox1AddSa.TextChanged += new System.EventHandler(this.textBox1AddSa_TextChanged);
            this.textBox1AddSa.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // button1AddSave
            // 
            this.button1AddSave.Location = new System.Drawing.Point(560, 485);
            this.button1AddSave.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.button1AddSave.Name = "button1AddSave";
            this.button1AddSave.Size = new System.Drawing.Size(273, 64);
            this.button1AddSave.TabIndex = 32;
            this.button1AddSave.Text = "Save";
            this.button1AddSave.UseVisualStyleBackColor = true;
            this.button1AddSave.Click += new System.EventHandler(this.button1CAddSave_Click_1);
            // 
            // textBox4AddPNum
            // 
            this.textBox4AddPNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox4AddPNum.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox4AddPNum.ForeColor = System.Drawing.Color.Gray;
            this.textBox4AddPNum.Location = new System.Drawing.Point(510, 263);
            this.textBox4AddPNum.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox4AddPNum.Multiline = true;
            this.textBox4AddPNum.Name = "textBox4AddPNum";
            this.textBox4AddPNum.Size = new System.Drawing.Size(391, 38);
            this.textBox4AddPNum.TabIndex = 28;
            this.textBox4AddPNum.Tag = "Phone Number";
            this.textBox4AddPNum.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // textBox5AddLName
            // 
            this.textBox5AddLName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox5AddLName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox5AddLName.ForeColor = System.Drawing.Color.Gray;
            this.textBox5AddLName.Location = new System.Drawing.Point(510, 337);
            this.textBox5AddLName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox5AddLName.Multiline = true;
            this.textBox5AddLName.Name = "textBox5AddLName";
            this.textBox5AddLName.Size = new System.Drawing.Size(391, 38);
            this.textBox5AddLName.TabIndex = 25;
            this.textBox5AddLName.Tag = "Last Name";
            this.textBox5AddLName.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // textBox6AddPass
            // 
            this.textBox6AddPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox6AddPass.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox6AddPass.ForeColor = System.Drawing.Color.Gray;
            this.textBox6AddPass.Location = new System.Drawing.Point(510, 411);
            this.textBox6AddPass.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox6AddPass.Multiline = true;
            this.textBox6AddPass.Name = "textBox6AddPass";
            this.textBox6AddPass.Size = new System.Drawing.Size(391, 38);
            this.textBox6AddPass.TabIndex = 24;
            this.textBox6AddPass.Tag = "Password";
            this.textBox6AddPass.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // textBox2AddEm
            // 
            this.textBox2AddEm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox2AddEm.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox2AddEm.ForeColor = System.Drawing.Color.Gray;
            this.textBox2AddEm.Location = new System.Drawing.Point(52, 411);
            this.textBox2AddEm.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox2AddEm.Multiline = true;
            this.textBox2AddEm.Name = "textBox2AddEm";
            this.textBox2AddEm.Size = new System.Drawing.Size(391, 38);
            this.textBox2AddEm.TabIndex = 20;
            this.textBox2AddEm.Tag = "Email";
            this.textBox2AddEm.TextChanged += new System.EventHandler(this.textBox2AddEm_TextChanged);
            this.textBox2AddEm.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // textBox2AddFName
            // 
            this.textBox2AddFName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox2AddFName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox2AddFName.ForeColor = System.Drawing.Color.Gray;
            this.textBox2AddFName.Location = new System.Drawing.Point(52, 337);
            this.textBox2AddFName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox2AddFName.Multiline = true;
            this.textBox2AddFName.Name = "textBox2AddFName";
            this.textBox2AddFName.Size = new System.Drawing.Size(391, 38);
            this.textBox2AddFName.TabIndex = 17;
            this.textBox2AddFName.Tag = "First Name";
            this.textBox2AddFName.TextChanged += new System.EventHandler(this.textBox2AddFName_TextChanged);
            this.textBox2AddFName.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // textBox1AddAccNum
            // 
            this.textBox1AddAccNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox1AddAccNum.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox1AddAccNum.ForeColor = System.Drawing.Color.Gray;
            this.textBox1AddAccNum.Location = new System.Drawing.Point(52, 263);
            this.textBox1AddAccNum.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox1AddAccNum.Multiline = true;
            this.textBox1AddAccNum.Name = "textBox1AddAccNum";
            this.textBox1AddAccNum.Size = new System.Drawing.Size(391, 38);
            this.textBox1AddAccNum.TabIndex = 16;
            this.textBox1AddAccNum.Tag = "Account Number";
            this.textBox1AddAccNum.Validating += new System.ComponentModel.CancelEventHandler(this.TextBox1_Validating);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(323, 28);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(343, 38);
            this.label2.TabIndex = 14;
            this.label2.Text = "Employees management";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.aa;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(407, 68);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(160, 144);
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.comboBox1);
            this.tabPage3.Controls.Add(this.label9);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.label7);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.textBox1USa);
            this.tabPage3.Controls.Add(this.button1SaveUpdate);
            this.tabPage3.Controls.Add(this.textBox2UPNum);
            this.tabPage3.Controls.Add(this.textBox3ULName);
            this.tabPage3.Controls.Add(this.textBox4UPass);
            this.tabPage3.Controls.Add(this.textBox5UEm);
            this.tabPage3.Controls.Add(this.textBox6UFName);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Controls.Add(this.pictureBox3);
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tabPage3.Size = new System.Drawing.Size(1076, 622);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Update Employee ";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(347, 229);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(307, 24);
            this.comboBox1.TabIndex = 48;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label9.Location = new System.Drawing.Point(561, 289);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(148, 24);
            this.label9.TabIndex = 47;
            this.label9.Text = "Phone Number:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label8.Location = new System.Drawing.Point(561, 361);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 24);
            this.label8.TabIndex = 46;
            this.label8.Text = "Last Name:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label7.Location = new System.Drawing.Point(111, 286);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 24);
            this.label7.TabIndex = 45;
            this.label7.Text = "Email:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label4.Location = new System.Drawing.Point(111, 432);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 24);
            this.label4.TabIndex = 42;
            this.label4.Text = "Salary:";
            // 
            // textBox1USa
            // 
            this.textBox1USa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox1USa.Enabled = false;
            this.textBox1USa.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox1USa.ForeColor = System.Drawing.Color.Gray;
            this.textBox1USa.Location = new System.Drawing.Point(88, 459);
            this.textBox1USa.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox1USa.Multiline = true;
            this.textBox1USa.Name = "textBox1USa";
            this.textBox1USa.Size = new System.Drawing.Size(391, 38);
            this.textBox1USa.TabIndex = 41;
            this.textBox1USa.Tag = "Salary";
            // 
            // button1SaveUpdate
            // 
            this.button1SaveUpdate.Enabled = false;
            this.button1SaveUpdate.Location = new System.Drawing.Point(352, 527);
            this.button1SaveUpdate.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.button1SaveUpdate.Name = "button1SaveUpdate";
            this.button1SaveUpdate.Size = new System.Drawing.Size(273, 64);
            this.button1SaveUpdate.TabIndex = 40;
            this.button1SaveUpdate.Text = "Save";
            this.button1SaveUpdate.UseVisualStyleBackColor = true;
            this.button1SaveUpdate.Click += new System.EventHandler(this.button1SaveUpdate_Click);
            // 
            // textBox2UPNum
            // 
            this.textBox2UPNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox2UPNum.Enabled = false;
            this.textBox2UPNum.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox2UPNum.ForeColor = System.Drawing.Color.Gray;
            this.textBox2UPNum.Location = new System.Drawing.Point(546, 315);
            this.textBox2UPNum.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox2UPNum.Multiline = true;
            this.textBox2UPNum.Name = "textBox2UPNum";
            this.textBox2UPNum.Size = new System.Drawing.Size(391, 38);
            this.textBox2UPNum.TabIndex = 39;
            this.textBox2UPNum.Tag = "Phone Number";
            // 
            // textBox3ULName
            // 
            this.textBox3ULName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox3ULName.Enabled = false;
            this.textBox3ULName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox3ULName.ForeColor = System.Drawing.Color.Gray;
            this.textBox3ULName.Location = new System.Drawing.Point(546, 384);
            this.textBox3ULName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox3ULName.Multiline = true;
            this.textBox3ULName.Name = "textBox3ULName";
            this.textBox3ULName.Size = new System.Drawing.Size(391, 38);
            this.textBox3ULName.TabIndex = 38;
            this.textBox3ULName.Tag = "Last Name";
            // 
            // textBox4UPass
            // 
            this.textBox4UPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox4UPass.Enabled = false;
            this.textBox4UPass.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox4UPass.ForeColor = System.Drawing.Color.Gray;
            this.textBox4UPass.Location = new System.Drawing.Point(546, 459);
            this.textBox4UPass.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox4UPass.Multiline = true;
            this.textBox4UPass.Name = "textBox4UPass";
            this.textBox4UPass.Size = new System.Drawing.Size(391, 38);
            this.textBox4UPass.TabIndex = 37;
            this.textBox4UPass.Tag = "Password";
            // 
            // textBox5UEm
            // 
            this.textBox5UEm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox5UEm.Enabled = false;
            this.textBox5UEm.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox5UEm.ForeColor = System.Drawing.Color.Gray;
            this.textBox5UEm.Location = new System.Drawing.Point(88, 315);
            this.textBox5UEm.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox5UEm.Multiline = true;
            this.textBox5UEm.Name = "textBox5UEm";
            this.textBox5UEm.Size = new System.Drawing.Size(391, 38);
            this.textBox5UEm.TabIndex = 36;
            this.textBox5UEm.Tag = "Email";
            // 
            // textBox6UFName
            // 
            this.textBox6UFName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.textBox6UFName.Enabled = false;
            this.textBox6UFName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.textBox6UFName.ForeColor = System.Drawing.Color.Gray;
            this.textBox6UFName.Location = new System.Drawing.Point(88, 384);
            this.textBox6UFName.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox6UFName.Multiline = true;
            this.textBox6UFName.Name = "textBox6UFName";
            this.textBox6UFName.Size = new System.Drawing.Size(391, 38);
            this.textBox6UFName.TabIndex = 35;
            this.textBox6UFName.Tag = "First Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(323, 28);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(343, 38);
            this.label3.TabIndex = 16;
            this.label3.Text = "Employees management";
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.aa;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(407, 68);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(160, 144);
            this.pictureBox3.TabIndex = 17;
            this.pictureBox3.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label6.Location = new System.Drawing.Point(111, 359);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 24);
            this.label6.TabIndex = 44;
            this.label6.Text = "First Name:";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label5.Location = new System.Drawing.Point(561, 433);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 24);
            this.label5.TabIndex = 43;
            this.label5.Text = "Password";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmManageEmployees
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 654);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Name = "frmManageEmployees";
            this.Text = "frmManageEmployees";
            this.Load += new System.EventHandler(this.frmManageEmployee_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.TextBox textBox4AddPNum;
        private System.Windows.Forms.TextBox textBox5AddLName;
        private System.Windows.Forms.TextBox textBox6AddPass;
        private System.Windows.Forms.TextBox textBox2AddEm;
        private System.Windows.Forms.TextBox textBox2AddFName;
        private System.Windows.Forms.TextBox textBox1AddAccNum;
        private System.Windows.Forms.Button button1AddSave;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1AccNum;
        private System.Windows.Forms.ColumnHeader columnHeader2Pass;
        private System.Windows.Forms.ColumnHeader columnHeader3FName;
        private System.Windows.Forms.ColumnHeader columnHeader4LName;
        private System.Windows.Forms.ColumnHeader columnHeader5Em;
        private System.Windows.Forms.ColumnHeader columnHeader6PNum;
        private System.Windows.Forms.ColumnHeader columnHeader7Sa;
        private System.Windows.Forms.TextBox textBox1CSearchToFind;
        private System.Windows.Forms.TextBox textBox1AddSa;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Button button1Delete;
        private System.Windows.Forms.TextBox textBox1USa;
        private System.Windows.Forms.Button button1SaveUpdate;
        private System.Windows.Forms.TextBox textBox2UPNum;
        private System.Windows.Forms.TextBox textBox3ULName;
        private System.Windows.Forms.TextBox textBox4UPass;
        private System.Windows.Forms.TextBox textBox5UEm;
        private System.Windows.Forms.TextBox textBox6UFName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}