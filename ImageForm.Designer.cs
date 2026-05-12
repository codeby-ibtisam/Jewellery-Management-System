namespace JewelleryShop
{
    partial class ImageForm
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
            pictureBox1 = new PictureBox();
            UpdateBtn = new Button();
            DeleteBtn = new Button();
            AddBtn = new Button();
            CustomerDGV = new DataGridView();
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
            Savee = new Button();
            button2 = new Button();
            Add = new Button();
            pictureBox = new PictureBox();
            label5 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CustomerDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LemonChiffon;
            panel1.Controls.Add(cmbSortOrder);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(UpdateBtn);
            panel1.Controls.Add(DeleteBtn);
            panel1.Controls.Add(AddBtn);
            panel1.Controls.Add(CustomerDGV);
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
            panel1.Controls.Add(Savee);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(Add);
            panel1.Controls.Add(pictureBox);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(797, 413);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // cmbSortOrder
            // 
            cmbSortOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbSortOrder.FormattingEnabled = true;
            cmbSortOrder.Location = new Point(619, 295);
            cmbSortOrder.Name = "cmbSortOrder";
            cmbSortOrder.Size = new Size(121, 23);
            cmbSortOrder.TabIndex = 61;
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
            UpdateBtn.Location = new Point(355, 356);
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
            DeleteBtn.Location = new Point(453, 356);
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
            AddBtn.Location = new Point(255, 356);
            AddBtn.Name = "AddBtn";
            AddBtn.Size = new Size(92, 33);
            AddBtn.TabIndex = 34;
            AddBtn.Text = "Add";
            AddBtn.UseVisualStyleBackColor = false;
            AddBtn.Click += SaveBtn_Click;
            // 
            // CustomerDGV
            // 
            CustomerDGV.BackgroundColor = Color.White;
            CustomerDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CustomerDGV.Location = new Point(209, 152);
            CustomerDGV.Name = "CustomerDGV";
            CustomerDGV.Size = new Size(371, 198);
            CustomerDGV.TabIndex = 33;
            CustomerDGV.CellContentClick += CustomerDGV_CellContentClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkOrange;
            label4.Location = new Point(21, 249);
            label4.Name = "label4";
            label4.Size = new Size(126, 19);
            label4.TabIndex = 32;
            label4.Text = "Customer CNIC";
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
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.images__3__Photoroom;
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
            label7.Size = new Size(135, 19);
            label7.TabIndex = 27;
            label7.Text = "Customer Phone";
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
            pictureBox4.Image = Properties.Resources.wqwwe_Photoroom;
            pictureBox4.Location = new Point(287, 115);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(24, 23);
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
            label2.Size = new Size(173, 25);
            label2.TabIndex = 22;
            label2.Text = "Customer Detail";
            // 
            // Savee
            // 
            Savee.Location = new Point(635, 252);
            Savee.Name = "Savee";
            Savee.Size = new Size(75, 23);
            Savee.TabIndex = 14;
            Savee.Text = "Exit";
            Savee.UseVisualStyleBackColor = true;
            Savee.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(687, 223);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 13;
            button2.Text = "Remove";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Add
            // 
            Add.Location = new Point(586, 223);
            Add.Name = "Add";
            Add.Size = new Size(75, 23);
            Add.TabIndex = 12;
            Add.Text = "Add";
            Add.UseVisualStyleBackColor = true;
            Add.Click += button1_Click;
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
            label5.Location = new Point(770, 4);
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
            // ImageForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(821, 437);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ImageForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Image";
            Load += ImageForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)CustomerDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label5;
        private Label label1;
        private Button button2;
        private Button Add;
        private PictureBox pictureBox;
        private Button Savee;
        private PictureBox pictureBox3;
        private Label label7;
        private TextBox contact;
        private Label label3;
        private TextBox name;
        private PictureBox pictureBox4;
        private Label label2;
        private Label label4;
        private TextBox cnic;
        private Label label6;
        private TextBox email;
        private DataGridView CustomerDGV;
        private Button UpdateBtn;
        private Button DeleteBtn;
        private Button AddBtn;
        private PictureBox pictureBox1;
        private ComboBox cmbSortOrder;
    }
}