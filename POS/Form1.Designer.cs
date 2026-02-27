namespace POS
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            closelbl = new Label();
            data1 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            ricetb = new TextBox();
            label16 = new Label();
            sandwichtb = new TextBox();
            friestb = new TextBox();
            pictureBox6 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox2 = new PictureBox();
            chickentb = new TextBox();
            saladtb = new TextBox();
            burgertb = new TextBox();
            ricecb = new CheckBox();
            sandwichcb = new CheckBox();
            friescb = new CheckBox();
            pictureBox5 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox1 = new PictureBox();
            label8 = new Label();
            chickencb = new CheckBox();
            label6 = new Label();
            saladcb = new CheckBox();
            label7 = new Label();
            label4 = new Label();
            label5 = new Label();
            burgercb = new CheckBox();
            label3 = new Label();
            panel5 = new Panel();
            fastmeal = new Label();
            panel3 = new Panel();
            pinetb = new TextBox();
            label2 = new Label();
            orangetb = new TextBox();
            pictureBox12 = new PictureBox();
            pictureBox11 = new PictureBox();
            pictureBox10 = new PictureBox();
            pictureBox9 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox7 = new PictureBox();
            colatb = new TextBox();
            panel4 = new Panel();
            label9 = new Label();
            teacb = new CheckBox();
            label10 = new Label();
            lemontb = new TextBox();
            label11 = new Label();
            watertb = new TextBox();
            label12 = new Label();
            teatb = new TextBox();
            watercb = new CheckBox();
            pinecb = new CheckBox();
            label13 = new Label();
            orangecb = new CheckBox();
            lemoncb = new CheckBox();
            colacb = new CheckBox();
            label14 = new Label();
            panel6 = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            subtotal = new Panel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            finalpricelbl = new Label();
            taxlbl = new Label();
            subtotallbl = new Label();
            label18 = new Label();
            label17 = new Label();
            label15 = new Label();
            invoice = new RichTextBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            panel6.SuspendLayout();
            subtotal.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkCyan;
            panel1.Controls.Add(closelbl);
            panel1.Controls.Add(data1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1012, 87);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // closelbl
            // 
            closelbl.AutoSize = true;
            closelbl.BackColor = Color.DarkCyan;
            closelbl.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            closelbl.ForeColor = SystemColors.Info;
            closelbl.Location = new Point(974, 9);
            closelbl.Name = "closelbl";
            closelbl.Size = new Size(26, 25);
            closelbl.TabIndex = 1;
            closelbl.Text = "X";
            closelbl.Click += close;
            // 
            // data1
            // 
            data1.AutoSize = true;
            data1.BackColor = Color.DarkCyan;
            data1.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            data1.ForeColor = SystemColors.Info;
            data1.Location = new Point(847, 62);
            data1.Name = "data1";
            data1.Size = new Size(50, 19);
            data1.TabIndex = 0;
            data1.Text = "Time";
            data1.Click += data1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkCyan;
            label1.Font = new Font("Tahoma", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(314, 29);
            label1.Name = "label1";
            label1.Size = new Size(370, 33);
            label1.TabIndex = 0;
            label1.Text = "BO PAING GYI Restaurant";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.PaleTurquoise;
            panel2.Controls.Add(ricetb);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(sandwichtb);
            panel2.Controls.Add(friestb);
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(chickentb);
            panel2.Controls.Add(saladtb);
            panel2.Controls.Add(burgertb);
            panel2.Controls.Add(ricecb);
            panel2.Controls.Add(sandwichcb);
            panel2.Controls.Add(friescb);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(chickencb);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(saladcb);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(burgercb);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(panel5);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 87);
            panel2.Name = "panel2";
            panel2.Size = new Size(243, 421);
            panel2.TabIndex = 1;
            // 
            // ricetb
            // 
            ricetb.Enabled = false;
            ricetb.Location = new Point(182, 331);
            ricetb.Multiline = true;
            ricetb.Name = "ricetb";
            ricetb.Size = new Size(51, 23);
            ricetb.TabIndex = 3;
            ricetb.Text = "0";
            ricetb.TextChanged += rice;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.PaleTurquoise;
            label16.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = SystemColors.ActiveCaptionText;
            label16.Location = new Point(95, 16);
            label16.Name = "label16";
            label16.Size = new Size(107, 25);
            label16.TabIndex = 0;
            label16.Text = "FastMeal";
            label16.Click += label1_Click;
            // 
            // sandwichtb
            // 
            sandwichtb.Enabled = false;
            sandwichtb.Location = new Point(182, 225);
            sandwichtb.Multiline = true;
            sandwichtb.Name = "sandwichtb";
            sandwichtb.Size = new Size(51, 23);
            sandwichtb.TabIndex = 3;
            sandwichtb.Text = "0";
            sandwichtb.TextChanged += sandwich;
            // 
            // friestb
            // 
            friestb.Enabled = false;
            friestb.Location = new Point(182, 118);
            friestb.Multiline = true;
            friestb.Name = "friestb";
            friestb.Size = new Size(51, 23);
            friestb.TabIndex = 3;
            friestb.Text = "0";
            friestb.TextChanged += friecb;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.PaleVioletRed;
            pictureBox6.BackgroundImageLayout = ImageLayout.Center;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.InitialImage = null;
            pictureBox6.Location = new Point(61, 324);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(51, 35);
            pictureBox6.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox6.TabIndex = 3;
            pictureBox6.TabStop = false;
            pictureBox6.Click += pictureBox1_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.PaleVioletRed;
            pictureBox4.BackgroundImageLayout = ImageLayout.Center;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.InitialImage = null;
            pictureBox4.Location = new Point(61, 217);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(51, 35);
            pictureBox4.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.PaleVioletRed;
            pictureBox2.BackgroundImageLayout = ImageLayout.Center;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.InitialImage = null;
            pictureBox2.Location = new Point(61, 111);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(51, 35);
            pictureBox2.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox1_Click;
            // 
            // chickentb
            // 
            chickentb.Enabled = false;
            chickentb.Location = new Point(182, 279);
            chickentb.Multiline = true;
            chickentb.Name = "chickentb";
            chickentb.Size = new Size(51, 23);
            chickentb.TabIndex = 3;
            chickentb.Text = "0";
            chickentb.TextChanged += chicken;
            // 
            // saladtb
            // 
            saladtb.Enabled = false;
            saladtb.Location = new Point(182, 171);
            saladtb.Multiline = true;
            saladtb.Name = "saladtb";
            saladtb.Size = new Size(51, 23);
            saladtb.TabIndex = 3;
            saladtb.Text = "0";
            saladtb.TextChanged += salad;
            // 
            // burgertb
            // 
            burgertb.Enabled = false;
            burgertb.Location = new Point(182, 66);
            burgertb.Multiline = true;
            burgertb.Name = "burgertb";
            burgertb.Size = new Size(51, 23);
            burgertb.TabIndex = 3;
            burgertb.Text = "0";
            burgertb.TextChanged += burger;
            // 
            // ricecb
            // 
            ricecb.AutoSize = true;
            ricecb.Location = new Point(43, 335);
            ricecb.Name = "ricecb";
            ricecb.Size = new Size(15, 14);
            ricecb.TabIndex = 1;
            ricecb.UseVisualStyleBackColor = true;
            ricecb.CheckedChanged += rice;
            // 
            // sandwichcb
            // 
            sandwichcb.AutoSize = true;
            sandwichcb.Location = new Point(43, 228);
            sandwichcb.Name = "sandwichcb";
            sandwichcb.Size = new Size(15, 14);
            sandwichcb.TabIndex = 1;
            sandwichcb.UseVisualStyleBackColor = true;
            sandwichcb.CheckedChanged += sandwich;
            // 
            // friescb
            // 
            friescb.AutoSize = true;
            friescb.Location = new Point(43, 122);
            friescb.Name = "friescb";
            friescb.Size = new Size(15, 14);
            friescb.TabIndex = 1;
            friescb.UseVisualStyleBackColor = true;
            friescb.CheckedChanged += friecb;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.PaleVioletRed;
            pictureBox5.BackgroundImageLayout = ImageLayout.Center;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.InitialImage = null;
            pictureBox5.Location = new Point(61, 271);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(51, 35);
            pictureBox5.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox5.TabIndex = 3;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.PaleVioletRed;
            pictureBox3.BackgroundImageLayout = ImageLayout.Center;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.InitialImage = null;
            pictureBox3.Location = new Point(61, 164);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(51, 35);
            pictureBox3.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.PaleVioletRed;
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(61, 58);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(51, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.PaleTurquoise;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(116, 333);
            label8.Name = "label8";
            label8.Size = new Size(34, 18);
            label8.TabIndex = 0;
            label8.Text = "Rice";
            label8.Click += label1_Click;
            // 
            // chickencb
            // 
            chickencb.AutoSize = true;
            chickencb.Location = new Point(43, 282);
            chickencb.Name = "chickencb";
            chickencb.Size = new Size(15, 14);
            chickencb.TabIndex = 1;
            chickencb.UseVisualStyleBackColor = true;
            chickencb.CheckedChanged += chicken;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.PaleTurquoise;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(116, 226);
            label6.Name = "label6";
            label6.Size = new Size(67, 18);
            label6.TabIndex = 0;
            label6.Text = "Sandwich";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            label6.Click += label1_Click;
            // 
            // saladcb
            // 
            saladcb.AutoSize = true;
            saladcb.Location = new Point(43, 175);
            saladcb.Name = "saladcb";
            saladcb.Size = new Size(15, 14);
            saladcb.TabIndex = 1;
            saladcb.UseVisualStyleBackColor = true;
            saladcb.CheckedChanged += salad;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.PaleTurquoise;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(113, 280);
            label7.Name = "label7";
            label7.Size = new Size(57, 18);
            label7.TabIndex = 0;
            label7.Text = "Chicken";
            label7.Click += label1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.PaleTurquoise;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(116, 120);
            label4.Name = "label4";
            label4.Size = new Size(38, 18);
            label4.TabIndex = 0;
            label4.Text = "Fries";
            label4.Click += label1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.PaleTurquoise;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaptionText;
            label5.Location = new Point(116, 173);
            label5.Name = "label5";
            label5.Size = new Size(42, 18);
            label5.TabIndex = 0;
            label5.Text = "Salad";
            label5.Click += label1_Click;
            // 
            // burgercb
            // 
            burgercb.AutoSize = true;
            burgercb.Location = new Point(43, 69);
            burgercb.Name = "burgercb";
            burgercb.Size = new Size(15, 14);
            burgercb.TabIndex = 1;
            burgercb.UseVisualStyleBackColor = true;
            burgercb.CheckedChanged += burger;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.PaleTurquoise;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(116, 67);
            label3.Name = "label3";
            label3.Size = new Size(51, 18);
            label3.TabIndex = 0;
            label3.Text = "Burger";
            label3.Click += label1_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.DarkCyan;
            panel5.Dock = DockStyle.Left;
            panel5.Location = new Point(0, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(32, 421);
            panel5.TabIndex = 3;
            // 
            // fastmeal
            // 
            fastmeal.AutoSize = true;
            fastmeal.BackColor = Color.CadetBlue;
            fastmeal.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            fastmeal.ForeColor = SystemColors.Info;
            fastmeal.Location = new Point(201, 7);
            fastmeal.Name = "fastmeal";
            fastmeal.Size = new Size(89, 25);
            fastmeal.TabIndex = 0;
            fastmeal.Text = "Invoice";
            fastmeal.Click += label1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.PaleTurquoise;
            panel3.Controls.Add(pinetb);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(orangetb);
            panel3.Controls.Add(pictureBox12);
            panel3.Controls.Add(pictureBox11);
            panel3.Controls.Add(pictureBox10);
            panel3.Controls.Add(pictureBox9);
            panel3.Controls.Add(pictureBox8);
            panel3.Controls.Add(pictureBox7);
            panel3.Controls.Add(colatb);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(teacb);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(lemontb);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(watertb);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(teatb);
            panel3.Controls.Add(watercb);
            panel3.Controls.Add(pinecb);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(orangecb);
            panel3.Controls.Add(lemoncb);
            panel3.Controls.Add(colacb);
            panel3.Controls.Add(label14);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(771, 87);
            panel3.Name = "panel3";
            panel3.Size = new Size(241, 421);
            panel3.TabIndex = 2;
            // 
            // pinetb
            // 
            pinetb.Enabled = false;
            pinetb.Location = new Point(142, 331);
            pinetb.Multiline = true;
            pinetb.Name = "pinetb";
            pinetb.Size = new Size(51, 23);
            pinetb.TabIndex = 3;
            pinetb.Text = "0";
            pinetb.TextChanged += pine;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.PaleTurquoise;
            label2.Font = new Font("Tahoma", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(63, 16);
            label2.Name = "label2";
            label2.Size = new Size(80, 25);
            label2.TabIndex = 0;
            label2.Text = "Drinks";
            label2.Click += label1_Click;
            // 
            // orangetb
            // 
            orangetb.Enabled = false;
            orangetb.Location = new Point(142, 224);
            orangetb.Multiline = true;
            orangetb.Name = "orangetb";
            orangetb.Size = new Size(51, 23);
            orangetb.TabIndex = 3;
            orangetb.Text = "0";
            orangetb.TextChanged += orange;
            // 
            // pictureBox12
            // 
            pictureBox12.BackColor = Color.PaleVioletRed;
            pictureBox12.BackgroundImageLayout = ImageLayout.Center;
            pictureBox12.Image = (Image)resources.GetObject("pictureBox12.Image");
            pictureBox12.InitialImage = null;
            pictureBox12.Location = new Point(36, 322);
            pictureBox12.Name = "pictureBox12";
            pictureBox12.Size = new Size(51, 35);
            pictureBox12.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox12.TabIndex = 3;
            pictureBox12.TabStop = false;
            pictureBox12.Click += pictureBox1_Click;
            // 
            // pictureBox11
            // 
            pictureBox11.BackColor = Color.PaleVioletRed;
            pictureBox11.BackgroundImageLayout = ImageLayout.Center;
            pictureBox11.Image = (Image)resources.GetObject("pictureBox11.Image");
            pictureBox11.InitialImage = null;
            pictureBox11.Location = new Point(35, 269);
            pictureBox11.Name = "pictureBox11";
            pictureBox11.Size = new Size(51, 35);
            pictureBox11.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox11.TabIndex = 3;
            pictureBox11.TabStop = false;
            pictureBox11.Click += pictureBox1_Click;
            // 
            // pictureBox10
            // 
            pictureBox10.BackColor = Color.PaleVioletRed;
            pictureBox10.BackgroundImageLayout = ImageLayout.Center;
            pictureBox10.Image = (Image)resources.GetObject("pictureBox10.Image");
            pictureBox10.InitialImage = null;
            pictureBox10.Location = new Point(36, 217);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(51, 35);
            pictureBox10.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox10.TabIndex = 3;
            pictureBox10.TabStop = false;
            pictureBox10.Click += pictureBox1_Click;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.PaleVioletRed;
            pictureBox9.BackgroundImageLayout = ImageLayout.Center;
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.InitialImage = null;
            pictureBox9.Location = new Point(35, 164);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(51, 35);
            pictureBox9.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox9.TabIndex = 3;
            pictureBox9.TabStop = false;
            pictureBox9.Click += pictureBox1_Click;
            // 
            // pictureBox8
            // 
            pictureBox8.BackColor = Color.PaleVioletRed;
            pictureBox8.BackgroundImageLayout = ImageLayout.Center;
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.InitialImage = null;
            pictureBox8.Location = new Point(37, 111);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(51, 35);
            pictureBox8.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox8.TabIndex = 3;
            pictureBox8.TabStop = false;
            pictureBox8.Click += pictureBox1_Click;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.PaleVioletRed;
            pictureBox7.BackgroundImageLayout = ImageLayout.Center;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.InitialImage = null;
            pictureBox7.Location = new Point(36, 58);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(51, 35);
            pictureBox7.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox7.TabIndex = 3;
            pictureBox7.TabStop = false;
            pictureBox7.Click += pictureBox1_Click;
            // 
            // colatb
            // 
            colatb.Enabled = false;
            colatb.Location = new Point(142, 118);
            colatb.Multiline = true;
            colatb.Name = "colatb";
            colatb.Size = new Size(51, 23);
            colatb.TabIndex = 3;
            colatb.Text = "0";
            colatb.TextChanged += cola;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkCyan;
            panel4.Dock = DockStyle.Right;
            panel4.Location = new Point(214, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(27, 421);
            panel4.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.PaleTurquoise;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(91, 66);
            label9.Name = "label9";
            label9.Size = new Size(34, 18);
            label9.TabIndex = 0;
            label9.Text = "Tea";
            label9.Click += label1_Click;
            // 
            // teacb
            // 
            teacb.AutoSize = true;
            teacb.Location = new Point(18, 68);
            teacb.Name = "teacb";
            teacb.Size = new Size(15, 14);
            teacb.TabIndex = 1;
            teacb.UseVisualStyleBackColor = true;
            teacb.CheckedChanged += tea;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.PaleTurquoise;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(91, 172);
            label10.Name = "label10";
            label10.Size = new Size(48, 18);
            label10.TabIndex = 0;
            label10.Text = "Water";
            label10.Click += label1_Click;
            // 
            // lemontb
            // 
            lemontb.Enabled = false;
            lemontb.Location = new Point(142, 278);
            lemontb.Multiline = true;
            lemontb.Name = "lemontb";
            lemontb.Size = new Size(51, 23);
            lemontb.TabIndex = 3;
            lemontb.Text = "0";
            lemontb.TextChanged += lemon;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.PaleTurquoise;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(91, 119);
            label11.Name = "label11";
            label11.Size = new Size(35, 18);
            label11.TabIndex = 0;
            label11.Text = "Cola";
            label11.Click += label1_Click;
            // 
            // watertb
            // 
            watertb.Enabled = false;
            watertb.Location = new Point(142, 171);
            watertb.Multiline = true;
            watertb.Name = "watertb";
            watertb.Size = new Size(51, 23);
            watertb.TabIndex = 3;
            watertb.Text = "0";
            watertb.TextChanged += water;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.PaleTurquoise;
            label12.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(91, 279);
            label12.Name = "label12";
            label12.Size = new Size(52, 18);
            label12.TabIndex = 0;
            label12.Text = "Lemon";
            label12.Click += label1_Click;
            // 
            // teatb
            // 
            teatb.Enabled = false;
            teatb.Location = new Point(142, 65);
            teatb.Multiline = true;
            teatb.Name = "teatb";
            teatb.Size = new Size(51, 23);
            teatb.TabIndex = 3;
            teatb.Text = "0";
            teatb.TextChanged += tea;
            // 
            // watercb
            // 
            watercb.AutoSize = true;
            watercb.Location = new Point(18, 174);
            watercb.Name = "watercb";
            watercb.Size = new Size(15, 14);
            watercb.TabIndex = 1;
            watercb.UseVisualStyleBackColor = true;
            watercb.CheckedChanged += water;
            // 
            // pinecb
            // 
            pinecb.AutoSize = true;
            pinecb.Location = new Point(18, 334);
            pinecb.Name = "pinecb";
            pinecb.Size = new Size(15, 14);
            pinecb.TabIndex = 1;
            pinecb.UseVisualStyleBackColor = true;
            pinecb.CheckedChanged += pine;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.PaleTurquoise;
            label13.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ActiveCaptionText;
            label13.Location = new Point(89, 225);
            label13.Name = "label13";
            label13.Size = new Size(56, 18);
            label13.TabIndex = 0;
            label13.Text = "Orange";
            label13.Click += label1_Click;
            // 
            // orangecb
            // 
            orangecb.AutoSize = true;
            orangecb.Location = new Point(18, 227);
            orangecb.Name = "orangecb";
            orangecb.Size = new Size(15, 14);
            orangecb.TabIndex = 1;
            orangecb.UseVisualStyleBackColor = true;
            orangecb.CheckedChanged += orange;
            // 
            // lemoncb
            // 
            lemoncb.AutoSize = true;
            lemoncb.Location = new Point(18, 281);
            lemoncb.Name = "lemoncb";
            lemoncb.Size = new Size(15, 14);
            lemoncb.TabIndex = 1;
            lemoncb.UseVisualStyleBackColor = true;
            lemoncb.CheckedChanged += lemon;
            // 
            // colacb
            // 
            colacb.AutoSize = true;
            colacb.Location = new Point(18, 121);
            colacb.Name = "colacb";
            colacb.Size = new Size(15, 14);
            colacb.TabIndex = 1;
            colacb.UseVisualStyleBackColor = true;
            colacb.CheckedChanged += cola;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.PaleTurquoise;
            label14.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.ForeColor = SystemColors.ActiveCaptionText;
            label14.Location = new Point(91, 332);
            label14.Name = "label14";
            label14.Size = new Size(34, 18);
            label14.TabIndex = 0;
            label14.Text = "Pine";
            label14.Click += label1_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.CadetBlue;
            panel6.Controls.Add(fastmeal);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(243, 87);
            panel6.Name = "panel6";
            panel6.Size = new Size(528, 41);
            panel6.TabIndex = 3;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // subtotal
            // 
            subtotal.Controls.Add(button3);
            subtotal.Controls.Add(button2);
            subtotal.Controls.Add(button1);
            subtotal.Controls.Add(finalpricelbl);
            subtotal.Controls.Add(taxlbl);
            subtotal.Controls.Add(subtotallbl);
            subtotal.Controls.Add(label18);
            subtotal.Controls.Add(label17);
            subtotal.Controls.Add(label15);
            subtotal.Dock = DockStyle.Bottom;
            subtotal.Location = new Point(243, 409);
            subtotal.Name = "subtotal";
            subtotal.Size = new Size(528, 99);
            subtotal.TabIndex = 4;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Location = new Point(410, 64);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 11;
            button3.Text = "PRINT";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ActiveCaption;
            button2.Location = new Point(221, 64);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 10;
            button2.Text = "ADD";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(35, 64);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 9;
            button1.Text = "RESET";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // finalpricelbl
            // 
            finalpricelbl.AutoSize = true;
            finalpricelbl.BackColor = SystemColors.ButtonHighlight;
            finalpricelbl.Font = new Font("Zawgyi-One", 11.25F);
            finalpricelbl.ForeColor = SystemColors.ActiveCaptionText;
            finalpricelbl.Location = new Point(456, 9);
            finalpricelbl.Name = "finalpricelbl";
            finalpricelbl.Size = new Size(42, 25);
            finalpricelbl.TabIndex = 8;
            finalpricelbl.Text = "--/ks";
            finalpricelbl.Click += label21_Click;
            // 
            // taxlbl
            // 
            taxlbl.AutoSize = true;
            taxlbl.BackColor = SystemColors.ButtonHighlight;
            taxlbl.Font = new Font("Zawgyi-One", 11.25F);
            taxlbl.ForeColor = SystemColors.ActiveCaptionText;
            taxlbl.Location = new Point(271, 9);
            taxlbl.Name = "taxlbl";
            taxlbl.Size = new Size(42, 25);
            taxlbl.TabIndex = 7;
            taxlbl.Text = "--/ks";
            // 
            // subtotallbl
            // 
            subtotallbl.AutoSize = true;
            subtotallbl.BackColor = SystemColors.ButtonHighlight;
            subtotallbl.Font = new Font("Zawgyi-One", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subtotallbl.ForeColor = SystemColors.ActiveCaptionText;
            subtotallbl.Location = new Point(96, 6);
            subtotallbl.Name = "subtotallbl";
            subtotallbl.Size = new Size(42, 25);
            subtotallbl.TabIndex = 6;
            subtotallbl.Text = "--/ks";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = SystemColors.ButtonHighlight;
            label18.Font = new Font("Tahoma", 9.75F, FontStyle.Bold);
            label18.ForeColor = Color.SeaGreen;
            label18.Location = new Point(390, 12);
            label18.Name = "label18";
            label18.Size = new Size(39, 16);
            label18.TabIndex = 5;
            label18.Text = "Total";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = SystemColors.ButtonHighlight;
            label17.Font = new Font("Tahoma", 9.75F, FontStyle.Bold);
            label17.ForeColor = Color.SeaGreen;
            label17.Location = new Point(221, 12);
            label17.Name = "label17";
            label17.Size = new Size(29, 16);
            label17.TabIndex = 2;
            label17.Text = "Tax";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = SystemColors.ButtonHighlight;
            label15.Font = new Font("Tahoma", 9.75F, FontStyle.Bold);
            label15.ForeColor = Color.SeaGreen;
            label15.Location = new Point(15, 11);
            label15.Name = "label15";
            label15.Size = new Size(62, 16);
            label15.TabIndex = 1;
            label15.Text = "Subtotal";
            // 
            // invoice
            // 
            invoice.BorderStyle = BorderStyle.None;
            invoice.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            invoice.Location = new Point(246, 134);
            invoice.Name = "invoice";
            invoice.Size = new Size(519, 269);
            invoice.TabIndex = 5;
            invoice.Text = "";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1012, 508);
            Controls.Add(invoice);
            Controls.Add(subtotal);
            Controls.Add(panel6);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterParent;
            Text = "none";
            TextChanged += rice;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox12).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox11).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            subtotal.ResumeLayout(false);
            subtotal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label1;
        private Panel panel5;
        private Panel panel4;
        private Label fastmeal;
        private CheckBox burgercb;
        private Label label2;
        private PictureBox pictureBox1;
        private Label label3;
        private TextBox burgertb;
        private TextBox friestb;
        private PictureBox pictureBox2;
        private CheckBox friescb;
        private Label label4;
        private TextBox ricetb;
        private TextBox sandwichtb;
        private PictureBox pictureBox6;
        private PictureBox pictureBox4;
        private TextBox chickentb;
        private TextBox saladtb;
        private CheckBox ricecb;
        private CheckBox sandwichcb;
        private PictureBox pictureBox5;
        private PictureBox pictureBox3;
        private Label label8;
        private CheckBox chickencb;
        private Label label6;
        private CheckBox saladcb;
        private Label label7;
        private Label label5;
        private TextBox pinetb;
        private TextBox orangetb;
        private TextBox colatb;
        private Label label9;
        private CheckBox teacb;
        private Label label10;
        private TextBox lemontb;
        private Label label11;
        private TextBox watertb;
        private Label label12;
        private TextBox teatb;
        private CheckBox watercb;
        private CheckBox pinecb;
        private Label label13;
        private CheckBox orangecb;
        private CheckBox lemoncb;
        private CheckBox colacb;
        private Label label14;
        private PictureBox pictureBox7;
        private PictureBox pictureBox12;
        private PictureBox pictureBox11;
        private PictureBox pictureBox10;
        private PictureBox pictureBox9;
        private PictureBox pictureBox8;
        private Panel panel6;
        private Label data1;
        private Label label16;
        private System.Windows.Forms.Timer timer1;
        private Label closelbl;
        private Panel subtotal;
        private Label subtotallbl;
        private Label label18;
        private Label label17;
        private Label label15;
        private Button button1;
        private Label finalpricelbl;
        private Label taxlbl;
        private Button button3;
        private Button button2;
        private RichTextBox invoice;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}
