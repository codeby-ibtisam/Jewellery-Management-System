namespace JewelleryShop
{
    partial class Customers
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
            Add = new TextBox();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            label8 = new Label();
            LDVG = new DataGridView();
            Uptb = new Button();
            Delbt = new Button();
            SaveTb = new Button();
            pictureBox3 = new PictureBox();
            label7 = new Label();
            Ph = new TextBox();
            label3 = new Label();
            Ite = new TextBox();
            label5 = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LDVG).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.AntiqueWhite;
            panel1.Controls.Add(cmbSortOrder);
            panel1.Controls.Add(Add);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(LDVG);
            panel1.Controls.Add(Uptb);
            panel1.Controls.Add(Delbt);
            panel1.Controls.Add(SaveTb);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(Ph);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Ite);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 426);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // cmbSortOrder
            // 
            cmbSortOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbSortOrder.FormattingEnabled = true;
            cmbSortOrder.Location = new Point(613, 205);
            cmbSortOrder.Name = "cmbSortOrder";
            cmbSortOrder.Size = new Size(121, 23);
            cmbSortOrder.TabIndex = 60;
            // 
            // Add
            // 
            Add.BackColor = Color.AntiqueWhite;
            Add.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Add.ForeColor = Color.DarkOrange;
            Add.Location = new Point(535, 128);
            Add.Name = "Add";
            Add.Size = new Size(170, 29);
            Add.TabIndex = 30;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkOrange;
            label4.Location = new Point(535, 106);
            label4.Name = "label4";
            label4.Size = new Size(70, 19);
            label4.TabIndex = 29;
            label4.Text = "Address";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources._4034233;
            pictureBox4.Location = new Point(742, 397);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(32, 26);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 28;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DarkOrange;
            label8.Location = new Point(329, 214);
            label8.Name = "label8";
            label8.Size = new Size(144, 25);
            label8.TabIndex = 27;
            label8.Text = "Customer List";
            // 
            // LDVG
            // 
            LDVG.BackgroundColor = Color.White;
            LDVG.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            LDVG.Location = new Point(17, 244);
            LDVG.Name = "LDVG";
            LDVG.Size = new Size(739, 150);
            LDVG.TabIndex = 26;
            LDVG.CellContentClick += LDVG_CellContentClick;
            // 
            // Uptb
            // 
            Uptb.BackColor = Color.DarkOrange;
            Uptb.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Uptb.ForeColor = Color.AntiqueWhite;
            Uptb.Location = new Point(363, 178);
            Uptb.Name = "Uptb";
            Uptb.Size = new Size(92, 33);
            Uptb.TabIndex = 25;
            Uptb.Text = "Update";
            Uptb.UseVisualStyleBackColor = false;
            Uptb.Click += Uptb_Click;
            // 
            // Delbt
            // 
            Delbt.BackColor = Color.DarkOrange;
            Delbt.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Delbt.ForeColor = Color.AntiqueWhite;
            Delbt.Location = new Point(473, 178);
            Delbt.Name = "Delbt";
            Delbt.Size = new Size(92, 33);
            Delbt.TabIndex = 24;
            Delbt.Text = "Delete";
            Delbt.UseVisualStyleBackColor = false;
            Delbt.Click += Delbt_Click;
            // 
            // SaveTb
            // 
            SaveTb.BackColor = Color.DarkOrange;
            SaveTb.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaveTb.ForeColor = Color.AntiqueWhite;
            SaveTb.Location = new Point(248, 178);
            SaveTb.Name = "SaveTb";
            SaveTb.Size = new Size(92, 33);
            SaveTb.TabIndex = 22;
            SaveTb.Text = "Save";
            SaveTb.UseVisualStyleBackColor = false;
            SaveTb.Click += button1_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.images__3__Photoroom;
            pictureBox3.Location = new Point(349, 49);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(59, 55);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 21;
            pictureBox3.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkOrange;
            label7.Location = new Point(311, 106);
            label7.Name = "label7";
            label7.Size = new Size(135, 19);
            label7.TabIndex = 20;
            label7.Text = "Customer Phone";
            // 
            // Ph
            // 
            Ph.BackColor = Color.AntiqueWhite;
            Ph.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Ph.ForeColor = Color.DarkOrange;
            Ph.Location = new Point(311, 127);
            Ph.Name = "Ph";
            Ph.Size = new Size(170, 29);
            Ph.TabIndex = 19;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkOrange;
            label3.Location = new Point(77, 97);
            label3.Name = "label3";
            label3.Size = new Size(96, 19);
            label3.TabIndex = 13;
            label3.Text = "Item Name";
            // 
            // Ite
            // 
            Ite.BackColor = Color.AntiqueWhite;
            Ite.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Ite.ForeColor = Color.DarkOrange;
            Ite.Location = new Point(77, 127);
            Ite.Name = "Ite";
            Ite.Size = new Size(138, 29);
            Ite.TabIndex = 12;
            Ite.TextChanged += textBox1_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Orange;
            label5.Location = new Point(749, 4);
            label5.Name = "label5";
            label5.Size = new Size(23, 24);
            label5.TabIndex = 11;
            label5.Text = "X";
            label5.Click += label5_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.wqwwe_Photoroom;
            pictureBox2.Location = new Point(394, 18);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(24, 23);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 7;
            pictureBox2.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkOrange;
            label2.Location = new Point(422, 16);
            label2.Name = "label2";
            label2.Size = new Size(109, 25);
            label2.TabIndex = 6;
            label2.Text = "Customer";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkOrange;
            panel2.Location = new Point(429, 44);
            panel2.Name = "panel2";
            panel2.Size = new Size(100, 2);
            panel2.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.images_Photoroom__2_;
            pictureBox1.Location = new Point(242, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 35);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkOrange;
            label1.Location = new Point(271, 11);
            label1.Name = "label1";
            label1.Size = new Size(99, 25);
            label1.TabIndex = 0;
            label1.Text = "Products";
            label1.Click += label1_Click;
            // 
            // Customers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Customers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customers";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)LDVG).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox4;
        private Label label8;
        private DataGridView LDVG;
        private Button Uptb;
        private Button Delbt;
        private Button SaveTb;
        private PictureBox pictureBox3;
        private Label label7;
        private TextBox Ph;
        private Label label3;
        private TextBox Ite;
        private Label label5;
        private PictureBox pictureBox2;
        private Label label2;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label4;
        private TextBox Add;
        private ComboBox cmbSortOrder;
    }
}