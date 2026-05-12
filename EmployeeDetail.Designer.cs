namespace JewelleryShop
{
    partial class EmployeeDetail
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
            panel1 = new Panel();
            cmbSortOrder = new ComboBox();
            button4 = new Button();
            pictureBox1 = new PictureBox();
            UpdateBtn = new Button();
            DeleteBtn = new Button();
            AddBtn = new Button();
            ADGV = new DataGridView();
            label4 = new Label();
            cnic = new TextBox();
            label6 = new Label();
            email = new TextBox();
            pictureBox3 = new PictureBox();
            label7 = new Label();
            contact = new TextBox();
            label3 = new Label();
            name = new TextBox();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            pictureBox = new PictureBox();
            label5 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ADGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LemonChiffon;
            panel1.Controls.Add(cmbSortOrder);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(UpdateBtn);
            panel1.Controls.Add(DeleteBtn);
            panel1.Controls.Add(AddBtn);
            panel1.Controls.Add(ADGV);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cnic);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(email);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(contact);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(name);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(pictureBox);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(797, 413);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // cmbSortOrder
            // 
            cmbSortOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbSortOrder.FormattingEnabled = true;
            cmbSortOrder.Location = new Point(619, 281);
            cmbSortOrder.Name = "cmbSortOrder";
            cmbSortOrder.Size = new Size(121, 23);
            cmbSortOrder.TabIndex = 61;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.Orange;
            button4.Location = new Point(622, 30);
            button4.Name = "button4";
            button4.Size = new Size(113, 33);
            button4.TabIndex = 39;
            button4.Text = "Attendance";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._4034233;
            pictureBox1.Location = new Point(762, 385);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 38;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // UpdateBtn
            // 
            UpdateBtn.BackColor = Color.DarkOrange;
            UpdateBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UpdateBtn.ForeColor = Color.AntiqueWhite;
            UpdateBtn.Location = new Point(347, 356);
            UpdateBtn.Name = "UpdateBtn";
            UpdateBtn.Size = new Size(92, 33);
            UpdateBtn.TabIndex = 37;
            UpdateBtn.Text = "Update";
            UpdateBtn.UseVisualStyleBackColor = false;
            UpdateBtn.Click += UpdateBtn_Click;
            // 
            // DeleteBtn
            // 
            DeleteBtn.BackColor = Color.DarkOrange;
            DeleteBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeleteBtn.ForeColor = Color.AntiqueWhite;
            DeleteBtn.Location = new Point(445, 356);
            DeleteBtn.Name = "DeleteBtn";
            DeleteBtn.Size = new Size(92, 33);
            DeleteBtn.TabIndex = 36;
            DeleteBtn.Text = "Delete";
            DeleteBtn.UseVisualStyleBackColor = false;
            DeleteBtn.Click += DeleteBtn_Click;
            // 
            // AddBtn
            // 
            AddBtn.BackColor = Color.DarkOrange;
            AddBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AddBtn.ForeColor = Color.AntiqueWhite;
            AddBtn.Location = new Point(248, 356);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(92, 33);
            AddBtn.TabIndex = 34;
            AddBtn.Text = "Save";
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += AddBtn_Click;
            // 
            // ADGV
            // 
            ADGV.BackgroundColor = Color.White;
            ADGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ADGV.Location = new Point(209, 152);
            ADGV.Name = "ADGV";
            ADGV.Size = new Size(371, 198);
            ADGV.TabIndex = 33;
            ADGV.CellContentClick += ADGV_CellClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkOrange;
            label4.Location = new Point(21, 249);
            label4.Name = "label4";
            label4.Size = new Size(131, 19);
            label4.TabIndex = 32;
            label4.Text = "Employee CNIC";
            // 
            // cnic
            // 
            cnic.BackColor = Color.AntiqueWhite;
            cnic.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cnic.ForeColor = Color.DarkOrange;
            cnic.Location = new Point(21, 270);
            cnic.Name = "cnic";
            cnic.Size = new Size(170, 29);
            cnic.TabIndex = 31;
            cnic.TextChanged += cnic_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkOrange;
            label6.Location = new Point(21, 187);
            label6.Name = "label6";
            label6.Size = new Size(52, 19);
            label6.TabIndex = 30;
            label6.Text = "Email";
            // 
            // email
            // 
            email.BackColor = Color.AntiqueWhite;
            email.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            email.ForeColor = Color.DarkOrange;
            email.Location = new Point(21, 217);
            email.Name = "email";
            email.Size = new Size(138, 29);
            email.TabIndex = 29;
            email.TextChanged += email_TextChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.images__1__Photoroom;
            pictureBox3.Location = new Point(362, 46);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(59, 55);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 28;
            pictureBox3.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkOrange;
            label7.Location = new Point(21, 131);
            label7.Name = "label7";
            label7.Size = new Size(140, 19);
            label7.TabIndex = 27;
            label7.Text = "Employee Phone";
            // 
            // contact
            // 
            contact.BackColor = Color.AntiqueWhite;
            contact.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            contact.ForeColor = Color.DarkOrange;
            contact.Location = new Point(21, 152);
            contact.Name = "contact";
            contact.Size = new Size(170, 29);
            contact.TabIndex = 26;
            contact.TextChanged += contact_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkOrange;
            label3.Location = new Point(21, 69);
            label3.Name = "label3";
            label3.Size = new Size(58, 19);
            label3.TabIndex = 25;
            label3.Text = "Name";
            // 
            // name
            // 
            name.BackColor = Color.AntiqueWhite;
            name.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            name.ForeColor = Color.DarkOrange;
            name.Location = new Point(21, 99);
            name.Name = "name";
            name.Size = new Size(138, 29);
            name.TabIndex = 24;
            name.TextChanged += name_TextChanged;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.images__1__Photoroom1;
            pictureBox4.Location = new Point(273, 107);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(38, 39);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 23;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkOrange;
            label2.Location = new Point(309, 113);
            label2.Name = "label2";
            label2.Size = new Size(177, 25);
            label2.TabIndex = 22;
            label2.Text = "Employee Detail";
            // 
            // button3
            // 
            button3.Location = new Point(635, 252);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 14;
            button3.Text = "Exit";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(687, 223);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 13;
            button2.Text = "Remove";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(586, 223);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 12;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(619, 69);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(119, 120);
            pictureBox.TabIndex = 11;
            pictureBox.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Orange;
            label5.Location = new Point(771, 4);
            label5.Name = "label5";
            label5.Size = new Size(23, 24);
            label5.TabIndex = 10;
            label5.Text = "X";
            label5.Click += label5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Orange;
            label1.Location = new Point(273, 15);
            label1.Name = "label1";
            label1.Size = new Size(234, 28);
            label1.TabIndex = 2;
            label1.Text = "Gulfishan Jewellers";
            // 
            // EmployeeDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(823, 440);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EmployeeDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EmployeeDetail";
            Load += EmployeeDetail_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ADGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Button UpdateBtn;
        private Button DeleteBtn;
        private Button AddBtn;
        private DataGridView ADGV;
        private Label label4;
        private TextBox cnic;
        private Label label6;
        private TextBox email;
        private PictureBox pictureBox3;
        private Label label7;
        private TextBox contact;
        private Label label3;
        private TextBox name;
        private PictureBox pictureBox4;
        private Label label2;
        private Button button3;
        private Button button2;
        private Button button1;
        private PictureBox pictureBox;
        private Label label5;
        private Label label1;
        private Button button4;
        private ComboBox cmbSortOrder;
    }
}