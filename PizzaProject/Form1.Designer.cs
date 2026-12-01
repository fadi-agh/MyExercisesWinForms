namespace PizzaProject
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
            this.label1TitleOrder = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.radioButton1Small = new System.Windows.Forms.RadioButton();
            this.panel1Size = new System.Windows.Forms.Panel();
            this.radioButton3Larg = new System.Windows.Forms.RadioButton();
            this.radioButton2Med = new System.Windows.Forms.RadioButton();
            this.panel2Crust = new System.Windows.Forms.Panel();
            this.radioButton2Thik = new System.Windows.Forms.RadioButton();
            this.radioButton1Thin = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4Where = new System.Windows.Forms.Panel();
            this.radioButton2TakeOut = new System.Windows.Forms.RadioButton();
            this.radioButton1EatIn = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3Toppings = new System.Windows.Forms.Panel();
            this.checkBox6GrPe = new System.Windows.Forms.CheckBox();
            this.checkBox5Oli = new System.Windows.Forms.CheckBox();
            this.checkBox4On = new System.Windows.Forms.CheckBox();
            this.checkBox3To = new System.Windows.Forms.CheckBox();
            this.checkBox2Mu = new System.Windows.Forms.CheckBox();
            this.checkBox1ECh = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10Toppings = new System.Windows.Forms.Label();
            this.label10Crust = new System.Windows.Forms.Label();
            this.label11Where = new System.Windows.Forms.Label();
            this.label12Price = new System.Windows.Forms.Label();
            this.label13Size = new System.Windows.Forms.Label();
            this.button1Order = new System.Windows.Forms.Button();
            this.button2Reset = new System.Windows.Forms.Button();
            this.panel1Size.SuspendLayout();
            this.panel2Crust.SuspendLayout();
            this.panel4Where.SuspendLayout();
            this.panel3Toppings.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1TitleOrder
            // 
            this.label1TitleOrder.AccessibleRole = System.Windows.Forms.AccessibleRole.TitleBar;
            this.label1TitleOrder.AutoSize = true;
            this.label1TitleOrder.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label1TitleOrder.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1TitleOrder.Font = new System.Drawing.Font("Showcard Gothic", 40.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1TitleOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label1TitleOrder.Image = global::PizzaProject.Properties.Resources.لقطة_شاشة_2026_10_26_213555;
            this.label1TitleOrder.Location = new System.Drawing.Point(256, 9);
            this.label1TitleOrder.Name = "label1TitleOrder";
            this.label1TitleOrder.Size = new System.Drawing.Size(656, 85);
            this.label1TitleOrder.TabIndex = 0;
            this.label1TitleOrder.Text = "Make Your Order";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 26);
            this.label1.TabIndex = 2;
            this.label1.Text = "size";
            // 
            // radioButton1Small
            // 
            this.radioButton1Small.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton1Small.AutoSize = true;
            this.radioButton1Small.Checked = true;
            this.radioButton1Small.Location = new System.Drawing.Point(33, 62);
            this.radioButton1Small.Name = "radioButton1Small";
            this.radioButton1Small.Size = new System.Drawing.Size(49, 27);
            this.radioButton1Small.TabIndex = 2;
            this.radioButton1Small.TabStop = true;
            this.radioButton1Small.Tag = "500";
            this.radioButton1Small.Text = "Small";
            this.radioButton1Small.UseVisualStyleBackColor = true;
            this.radioButton1Small.CheckedChanged += new System.EventHandler(this.radioButton1Small_CheckedChanged);
            // 
            // panel1Size
            // 
            this.panel1Size.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1Size.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1Size.Controls.Add(this.radioButton3Larg);
            this.panel1Size.Controls.Add(this.radioButton2Med);
            this.panel1Size.Controls.Add(this.radioButton1Small);
            this.panel1Size.Controls.Add(this.label1);
            this.panel1Size.Location = new System.Drawing.Point(33, 585);
            this.panel1Size.Name = "panel1Size";
            this.panel1Size.Size = new System.Drawing.Size(340, 135);
            this.panel1Size.TabIndex = 3;
            this.panel1Size.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1Size_Paint);
            // 
            // radioButton3Larg
            // 
            this.radioButton3Larg.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton3Larg.AutoSize = true;
            this.radioButton3Larg.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.radioButton3Larg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.radioButton3Larg.Font = new System.Drawing.Font("Tahoma", 9F);
            this.radioButton3Larg.Location = new System.Drawing.Point(211, 62);
            this.radioButton3Larg.Name = "radioButton3Larg";
            this.radioButton3Larg.Size = new System.Drawing.Size(46, 28);
            this.radioButton3Larg.TabIndex = 4;
            this.radioButton3Larg.Tag = "1000";
            this.radioButton3Larg.Text = "Larg";
            this.radioButton3Larg.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.radioButton3Larg.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.radioButton3Larg.UseVisualStyleBackColor = false;
            this.radioButton3Larg.CheckedChanged += new System.EventHandler(this.radioButton3Larg_CheckedChanged);
            // 
            // radioButton2Med
            // 
            this.radioButton2Med.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton2Med.AutoSize = true;
            this.radioButton2Med.Location = new System.Drawing.Point(111, 62);
            this.radioButton2Med.Name = "radioButton2Med";
            this.radioButton2Med.Size = new System.Drawing.Size(65, 27);
            this.radioButton2Med.TabIndex = 3;
            this.radioButton2Med.Tag = "750";
            this.radioButton2Med.Text = "Meduim";
            this.radioButton2Med.UseVisualStyleBackColor = true;
            this.radioButton2Med.CheckedChanged += new System.EventHandler(this.radioButton2Med_CheckedChanged);
            // 
            // panel2Crust
            // 
            this.panel2Crust.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel2Crust.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2Crust.Controls.Add(this.radioButton2Thik);
            this.panel2Crust.Controls.Add(this.radioButton1Thin);
            this.panel2Crust.Controls.Add(this.label2);
            this.panel2Crust.Location = new System.Drawing.Point(84, 178);
            this.panel2Crust.Name = "panel2Crust";
            this.panel2Crust.Size = new System.Drawing.Size(242, 123);
            this.panel2Crust.TabIndex = 4;
            // 
            // radioButton2Thik
            // 
            this.radioButton2Thik.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton2Thik.AutoSize = true;
            this.radioButton2Thik.Location = new System.Drawing.Point(142, 62);
            this.radioButton2Thik.Name = "radioButton2Thik";
            this.radioButton2Thik.Size = new System.Drawing.Size(80, 27);
            this.radioButton2Thik.TabIndex = 3;
            this.radioButton2Thik.Tag = "100";
            this.radioButton2Thik.Text = "Thik Crust";
            this.radioButton2Thik.UseVisualStyleBackColor = true;
            this.radioButton2Thik.CheckedChanged += new System.EventHandler(this.radioButton2Thik_CheckedChanged);
            // 
            // radioButton1Thin
            // 
            this.radioButton1Thin.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton1Thin.AutoSize = true;
            this.radioButton1Thin.Checked = true;
            this.radioButton1Thin.Location = new System.Drawing.Point(21, 62);
            this.radioButton1Thin.Name = "radioButton1Thin";
            this.radioButton1Thin.Size = new System.Drawing.Size(81, 27);
            this.radioButton1Thin.TabIndex = 2;
            this.radioButton1Thin.TabStop = true;
            this.radioButton1Thin.Tag = "50";
            this.radioButton1Thin.Text = "Thin Crust";
            this.radioButton1Thin.UseVisualStyleBackColor = true;
            this.radioButton1Thin.CheckedChanged += new System.EventHandler(this.radioButton1Thin_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 26);
            this.label2.TabIndex = 2;
            this.label2.Text = "Crust Type";
            // 
            // panel4Where
            // 
            this.panel4Where.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel4Where.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4Where.Controls.Add(this.radioButton2TakeOut);
            this.panel4Where.Controls.Add(this.radioButton1EatIn);
            this.panel4Where.Controls.Add(this.label3);
            this.panel4Where.Location = new System.Drawing.Point(427, 410);
            this.panel4Where.Name = "panel4Where";
            this.panel4Where.Size = new System.Drawing.Size(305, 112);
            this.panel4Where.TabIndex = 5;
            // 
            // radioButton2TakeOut
            // 
            this.radioButton2TakeOut.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton2TakeOut.AutoSize = true;
            this.radioButton2TakeOut.Checked = true;
            this.radioButton2TakeOut.Location = new System.Drawing.Point(193, 76);
            this.radioButton2TakeOut.Name = "radioButton2TakeOut";
            this.radioButton2TakeOut.Size = new System.Drawing.Size(74, 27);
            this.radioButton2TakeOut.TabIndex = 3;
            this.radioButton2TakeOut.TabStop = true;
            this.radioButton2TakeOut.Text = "Take Out";
            this.radioButton2TakeOut.UseVisualStyleBackColor = true;
            this.radioButton2TakeOut.CheckedChanged += new System.EventHandler(this.radioButton2TakeOut_CheckedChanged);
            // 
            // radioButton1EatIn
            // 
            this.radioButton1EatIn.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton1EatIn.AutoSize = true;
            this.radioButton1EatIn.Location = new System.Drawing.Point(43, 76);
            this.radioButton1EatIn.Name = "radioButton1EatIn";
            this.radioButton1EatIn.Size = new System.Drawing.Size(54, 27);
            this.radioButton1EatIn.TabIndex = 2;
            this.radioButton1EatIn.Text = "Eat In";
            this.radioButton1EatIn.UseVisualStyleBackColor = true;
            this.radioButton1EatIn.CheckedChanged += new System.EventHandler(this.radioButton1EatIn_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(79, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 26);
            this.label3.TabIndex = 2;
            this.label3.Text = "Where To Eat";
            // 
            // panel3Toppings
            // 
            this.panel3Toppings.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel3Toppings.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.panel3Toppings.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3Toppings.Controls.Add(this.checkBox6GrPe);
            this.panel3Toppings.Controls.Add(this.checkBox5Oli);
            this.panel3Toppings.Controls.Add(this.checkBox4On);
            this.panel3Toppings.Controls.Add(this.checkBox3To);
            this.panel3Toppings.Controls.Add(this.checkBox2Mu);
            this.panel3Toppings.Controls.Add(this.checkBox1ECh);
            this.panel3Toppings.Controls.Add(this.label4);
            this.panel3Toppings.Location = new System.Drawing.Point(33, 341);
            this.panel3Toppings.Name = "panel3Toppings";
            this.panel3Toppings.Size = new System.Drawing.Size(340, 209);
            this.panel3Toppings.TabIndex = 6;
            // 
            // checkBox6GrPe
            // 
            this.checkBox6GrPe.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBox6GrPe.AutoSize = true;
            this.checkBox6GrPe.Location = new System.Drawing.Point(203, 151);
            this.checkBox6GrPe.Name = "checkBox6GrPe";
            this.checkBox6GrPe.Size = new System.Drawing.Size(107, 27);
            this.checkBox6GrPe.TabIndex = 8;
            this.checkBox6GrPe.Tag = "100";
            this.checkBox6GrPe.Text = "Green Peppers";
            this.checkBox6GrPe.UseVisualStyleBackColor = true;
            this.checkBox6GrPe.CheckedChanged += new System.EventHandler(this.checkBox6GrPe_CheckedChanged);
            // 
            // checkBox5Oli
            // 
            this.checkBox5Oli.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBox5Oli.AutoSize = true;
            this.checkBox5Oli.Location = new System.Drawing.Point(203, 109);
            this.checkBox5Oli.Name = "checkBox5Oli";
            this.checkBox5Oli.Size = new System.Drawing.Size(58, 27);
            this.checkBox5Oli.TabIndex = 7;
            this.checkBox5Oli.Tag = "100";
            this.checkBox5Oli.Text = "Olivers";
            this.checkBox5Oli.UseVisualStyleBackColor = true;
            this.checkBox5Oli.CheckedChanged += new System.EventHandler(this.checkBox5Oli_CheckedChanged);
            // 
            // checkBox4On
            // 
            this.checkBox4On.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBox4On.AutoSize = true;
            this.checkBox4On.Location = new System.Drawing.Point(203, 64);
            this.checkBox4On.Name = "checkBox4On";
            this.checkBox4On.Size = new System.Drawing.Size(54, 27);
            this.checkBox4On.TabIndex = 6;
            this.checkBox4On.Tag = "100";
            this.checkBox4On.Text = "Onion";
            this.checkBox4On.UseVisualStyleBackColor = true;
            this.checkBox4On.CheckedChanged += new System.EventHandler(this.checkBox4On_CheckedChanged);
            // 
            // checkBox3To
            // 
            this.checkBox3To.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBox3To.AutoSize = true;
            this.checkBox3To.Location = new System.Drawing.Point(49, 151);
            this.checkBox3To.Name = "checkBox3To";
            this.checkBox3To.Size = new System.Drawing.Size(79, 27);
            this.checkBox3To.TabIndex = 5;
            this.checkBox3To.Tag = "100";
            this.checkBox3To.Text = "Tomatoes";
            this.checkBox3To.UseVisualStyleBackColor = true;
            this.checkBox3To.CheckedChanged += new System.EventHandler(this.checkBox3To_CheckedChanged);
            // 
            // checkBox2Mu
            // 
            this.checkBox2Mu.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBox2Mu.AutoSize = true;
            this.checkBox2Mu.Location = new System.Drawing.Point(49, 109);
            this.checkBox2Mu.Name = "checkBox2Mu";
            this.checkBox2Mu.Size = new System.Drawing.Size(89, 27);
            this.checkBox2Mu.TabIndex = 4;
            this.checkBox2Mu.Tag = "100";
            this.checkBox2Mu.Text = "Mushrooms";
            this.checkBox2Mu.UseVisualStyleBackColor = true;
            this.checkBox2Mu.CheckedChanged += new System.EventHandler(this.checkBox2Mu_CheckedChanged);
            // 
            // checkBox1ECh
            // 
            this.checkBox1ECh.Appearance = System.Windows.Forms.Appearance.Button;
            this.checkBox1ECh.AutoSize = true;
            this.checkBox1ECh.Location = new System.Drawing.Point(49, 67);
            this.checkBox1ECh.Name = "checkBox1ECh";
            this.checkBox1ECh.Size = new System.Drawing.Size(92, 27);
            this.checkBox1ECh.TabIndex = 3;
            this.checkBox1ECh.Tag = "100";
            this.checkBox1ECh.Text = "Extra Chees";
            this.checkBox1ECh.UseVisualStyleBackColor = true;
            this.checkBox1ECh.CheckedChanged += new System.EventHandler(this.checkBox1ECh_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 26);
            this.label4.TabIndex = 2;
            this.label4.Text = "Toppings";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label5.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(431, 166);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 26);
            this.label5.TabIndex = 7;
            this.label5.Text = "size : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label6.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(431, 223);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 26);
            this.label6.TabIndex = 8;
            this.label6.Text = "Toppings : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label7.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(431, 275);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(134, 26);
            this.label7.TabIndex = 9;
            this.label7.Text = "Crust Type :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label8.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(431, 341);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(169, 26);
            this.label8.TabIndex = 10;
            this.label8.Text = "Where To Eat : ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label9.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(884, 425);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 26);
            this.label9.TabIndex = 15;
            this.label9.Text = "Price";
            // 
            // label10Toppings
            // 
            this.label10Toppings.AutoSize = true;
            this.label10Toppings.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label10Toppings.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10Toppings.Location = new System.Drawing.Point(586, 214);
            this.label10Toppings.Name = "label10Toppings";
            this.label10Toppings.Size = new System.Drawing.Size(36, 26);
            this.label10Toppings.TabIndex = 17;
            this.label10Toppings.Text = "....";
            // 
            // label10Crust
            // 
            this.label10Crust.AutoSize = true;
            this.label10Crust.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label10Crust.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10Crust.Location = new System.Drawing.Point(586, 275);
            this.label10Crust.Name = "label10Crust";
            this.label10Crust.Size = new System.Drawing.Size(36, 26);
            this.label10Crust.TabIndex = 18;
            this.label10Crust.Text = "....";
            // 
            // label11Where
            // 
            this.label11Where.AutoSize = true;
            this.label11Where.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label11Where.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11Where.Location = new System.Drawing.Point(606, 341);
            this.label11Where.Name = "label11Where";
            this.label11Where.Size = new System.Drawing.Size(36, 26);
            this.label11Where.TabIndex = 19;
            this.label11Where.Text = "....";
            // 
            // label12Price
            // 
            this.label12Price.AutoSize = true;
            this.label12Price.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label12Price.Font = new System.Drawing.Font("Forte", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12Price.ForeColor = System.Drawing.Color.ForestGreen;
            this.label12Price.Image = global::PizzaProject.Properties.Resources.لقطة_شاشة_2026_10_26_213555;
            this.label12Price.Location = new System.Drawing.Point(980, 407);
            this.label12Price.Name = "label12Price";
            this.label12Price.Size = new System.Drawing.Size(43, 44);
            this.label12Price.TabIndex = 20;
            this.label12Price.Text = "  ";
            this.label12Price.Click += new System.EventHandler(this.label12Price_Click);
            // 
            // label13Size
            // 
            this.label13Size.AutoSize = true;
            this.label13Size.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label13Size.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13Size.Location = new System.Drawing.Point(548, 166);
            this.label13Size.Name = "label13Size";
            this.label13Size.Size = new System.Drawing.Size(36, 26);
            this.label13Size.TabIndex = 21;
            this.label13Size.Text = "....";
            // 
            // button1Order
            // 
            this.button1Order.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button1Order.Location = new System.Drawing.Point(607, 571);
            this.button1Order.Name = "button1Order";
            this.button1Order.Size = new System.Drawing.Size(105, 41);
            this.button1Order.TabIndex = 22;
            this.button1Order.Text = "Order";
            this.button1Order.UseVisualStyleBackColor = false;
            this.button1Order.Click += new System.EventHandler(this.button1Order_Click);
            // 
            // button2Reset
            // 
            this.button2Reset.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button2Reset.Location = new System.Drawing.Point(436, 571);
            this.button2Reset.Name = "button2Reset";
            this.button2Reset.Size = new System.Drawing.Size(90, 42);
            this.button2Reset.TabIndex = 23;
            this.button2Reset.Text = "Reset";
            this.button2Reset.UseVisualStyleBackColor = false;
            this.button2Reset.Click += new System.EventHandler(this.button2Reset_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::PizzaProject.Properties.Resources.لقطة_شاشة_2026_10_26_213555;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1223, 854);
            this.Controls.Add(this.button2Reset);
            this.Controls.Add(this.button1Order);
            this.Controls.Add(this.label13Size);
            this.Controls.Add(this.label12Price);
            this.Controls.Add(this.label11Where);
            this.Controls.Add(this.label10Crust);
            this.Controls.Add(this.label10Toppings);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel3Toppings);
            this.Controls.Add(this.panel4Where);
            this.Controls.Add(this.panel2Crust);
            this.Controls.Add(this.panel1Size);
            this.Controls.Add(this.label1TitleOrder);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1Size.ResumeLayout(false);
            this.panel1Size.PerformLayout();
            this.panel2Crust.ResumeLayout(false);
            this.panel2Crust.PerformLayout();
            this.panel4Where.ResumeLayout(false);
            this.panel4Where.PerformLayout();
            this.panel3Toppings.ResumeLayout(false);
            this.panel3Toppings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1TitleOrder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton radioButton1Small;
        private System.Windows.Forms.Panel panel1Size;
        private System.Windows.Forms.RadioButton radioButton3Larg;
        private System.Windows.Forms.RadioButton radioButton2Med;
        private System.Windows.Forms.Panel panel2Crust;
        private System.Windows.Forms.RadioButton radioButton2Thik;
        private System.Windows.Forms.RadioButton radioButton1Thin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4Where;
        private System.Windows.Forms.RadioButton radioButton2TakeOut;
        private System.Windows.Forms.RadioButton radioButton1EatIn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3Toppings;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox6GrPe;
        private System.Windows.Forms.CheckBox checkBox5Oli;
        private System.Windows.Forms.CheckBox checkBox4On;
        private System.Windows.Forms.CheckBox checkBox3To;
        private System.Windows.Forms.CheckBox checkBox2Mu;
        private System.Windows.Forms.CheckBox checkBox1ECh;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10Toppings;
        private System.Windows.Forms.Label label10Crust;
        private System.Windows.Forms.Label label11Where;
        private System.Windows.Forms.Label label12Price;
        private System.Windows.Forms.Label label13Size;
        private System.Windows.Forms.Button button1Order;
        private System.Windows.Forms.Button button2Reset;
    }
}

