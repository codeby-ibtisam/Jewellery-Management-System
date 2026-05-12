namespace JewelleryShop
{
    partial class ItForm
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
            label4 = new Label();
            PerT = new TextBox();
            pictureBox4 = new PictureBox();
            label8 = new Label();
            IteDGV = new DataGridView();
            UpBtn = new Button();
            DeBtn = new Button();
            SaBtn = new Button();
            pictureBox3 = new PictureBox();
            label7 = new Label();
            Qtytb = new TextBox();
            label6 = new Label();
            Pricetb = new TextBox();
            Typecb = new ComboBox();
            Catcb = new ComboBox();
            label3 = new Label();
            Itemtb = new TextBox();
            label5 = new Label();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)IteDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.AntiqueWhite;
            panel1.Controls.Add(cmbSortOrder);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(PerT);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(IteDGV);
            panel1.Controls.Add(UpBtn);
            panel1.Controls.Add(DeBtn);
            panel1.Controls.Add(SaBtn);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(Qtytb);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(Pricetb);
            panel1.Controls.Add(Typecb);
            panel1.Controls.Add(Catcb);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(Itemtb);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(874, 426);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // cmbSortOrder
            // 
            cmbSortOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbSortOrder.FormattingEnabled = true;
            cmbSortOrder.Location = new Point(588, 217);
            cmbSortOrder.Name = "cmbSortOrder";
            cmbSortOrder.Size = new Size(121, 23);
            cmbSortOrder.TabIndex = 62;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkOrange;
            label4.Location = new Point(712, 95);
            label4.Name = "label4";
            label4.Size = new Size(111, 19);
            label4.TabIndex = 30;
            label4.Text = "Price Per Tola";
            // 
            // PerT
            // 
            PerT.BackColor = Color.AntiqueWhite;
            PerT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PerT.ForeColor = Color.DarkOrange;
            PerT.Location = new Point(712, 117);
            PerT.Name = "PerT";
            PerT.Size = new Size(126, 29);
            PerT.TabIndex = 29;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources._4034233;
            pictureBox4.Location = new Point(839, 397);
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
            label8.BackColor = Color.MistyRose;
            label8.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DarkOrange;
            label8.Location = new Point(329, 214);
            label8.Name = "label8";
            label8.Size = new Size(134, 25);
            label8.TabIndex = 27;
            label8.Text = "Products List";
            // 
            // IteDGV
            // 
            IteDGV.BackgroundColor = Color.White;
            IteDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            IteDGV.GridColor = Color.DarkOrange;
            IteDGV.Location = new Point(74, 244);
            IteDGV.Name = "IteDGV";
            IteDGV.Size = new Size(639, 150);
            IteDGV.TabIndex = 26;
            // 
            // UpBtn
            // 
            UpBtn.BackColor = Color.DarkOrange;
            UpBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UpBtn.ForeColor = Color.AntiqueWhite;
            UpBtn.Location = new Point(358, 178);
            UpBtn.Name = "UpBtn";
            UpBtn.Size = new Size(92, 33);
            UpBtn.TabIndex = 25;
            UpBtn.Text = "Update";
            UpBtn.UseVisualStyleBackColor = false;
            UpBtn.Click += UpBtn_Click;
            // 
            // DeBtn
            // 
            DeBtn.BackColor = Color.DarkOrange;
            DeBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DeBtn.ForeColor = Color.AntiqueWhite;
            DeBtn.Location = new Point(468, 178);
            DeBtn.Name = "DeBtn";
            DeBtn.Size = new Size(92, 33);
            DeBtn.TabIndex = 24;
            DeBtn.Text = "Delete";
            DeBtn.UseVisualStyleBackColor = false;
            DeBtn.Click += DeBtn_Click;
            // 
            // SaBtn
            // 
            SaBtn.BackColor = Color.DarkOrange;
            SaBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SaBtn.ForeColor = Color.AntiqueWhite;
            SaBtn.Location = new Point(243, 178);
            SaBtn.Name = "SaBtn";
            SaBtn.Size = new Size(92, 33);
            SaBtn.TabIndex = 22;
            SaBtn.Text = "Save";
            SaBtn.UseVisualStyleBackColor = false;
            SaBtn.Click += SaBtn_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.calcutta_gold_jewellery_500x500_Photoroom1;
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
            label7.Location = new Point(588, 95);
            label7.Name = "label7";
            label7.Size = new Size(74, 19);
            label7.TabIndex = 20;
            label7.Text = "Quantity";
            // 
            // Qtytb
            // 
            Qtytb.BackColor = Color.AntiqueWhite;
            Qtytb.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Qtytb.ForeColor = Color.DarkOrange;
            Qtytb.Location = new Point(568, 117);
            Qtytb.Name = "Qtytb";
            Qtytb.Size = new Size(138, 29);
            Qtytb.TabIndex = 19;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.DarkOrange;
            label6.Location = new Point(444, 95);
            label6.Name = "label6";
            label6.Size = new Size(47, 19);
            label6.TabIndex = 18;
            label6.Text = "Price";
            // 
            // Pricetb
            // 
            Pricetb.BackColor = Color.AntiqueWhite;
            Pricetb.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Pricetb.ForeColor = Color.DarkOrange;
            Pricetb.Location = new Point(424, 116);
            Pricetb.Name = "Pricetb";
            Pricetb.Size = new Size(138, 29);
            Pricetb.TabIndex = 17;
            // 
            // Typecb
            // 
            Typecb.Font = new Font("Segoe UI", 12F);
            Typecb.ForeColor = Color.DarkOrange;
            Typecb.FormattingEnabled = true;
            Typecb.Items.AddRange(new object[] { "Gold", "Silver", "Diamond" });
            Typecb.Location = new Point(297, 116);
            Typecb.Name = "Typecb";
            Typecb.Size = new Size(121, 29);
            Typecb.TabIndex = 16;
            Typecb.Text = "Types";
            // 
            // Catcb
            // 
            Catcb.Font = new Font("Segoe UI", 12F);
            Catcb.ForeColor = Color.DarkOrange;
            Catcb.FormattingEnabled = true;
            Catcb.Items.AddRange(new object[] { "Earning", "Necklace ", "Ring" });
            Catcb.Location = new Point(158, 116);
            Catcb.Name = "Catcb";
            Catcb.Size = new Size(121, 29);
            Catcb.TabIndex = 14;
            Catcb.Text = "Catagories";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkOrange;
            label3.Location = new Point(46, 86);
            label3.Name = "label3";
            label3.Size = new Size(49, 19);
            label3.TabIndex = 13;
            label3.Text = "Items";
            // 
            // Itemtb
            // 
            Itemtb.BackColor = Color.AntiqueWhite;
            Itemtb.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Itemtb.ForeColor = Color.DarkOrange;
            Itemtb.Location = new Point(3, 116);
            Itemtb.Name = "Itemtb";
            Itemtb.Size = new Size(138, 29);
            Itemtb.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Orange;
            label5.Location = new Point(848, 0);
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
            label2.Click += label2_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkOrange;
            panel2.Location = new Point(278, 39);
            panel2.Name = "panel2";
            panel2.Size = new Size(88, 2);
            panel2.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Yellow_diamond_illustration_on_transparent_background_PNG_Photoroom;
            pictureBox1.Location = new Point(248, 13);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(24, 23);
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
            // 
            // ItForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(898, 450);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ItForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Items";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)IteDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label2;
        private Label label5;
        private TextBox Itemtb;
        private ComboBox Catcb;
        private Label label3;
        private Label label7;
        private TextBox Qtytb;
        private Label label6;
        private TextBox Pricetb;
        private ComboBox Typecb;
        private PictureBox pictureBox3;
        private Button SaBtn;
        private Label label8;
        private DataGridView IteDGV;
        private Button UpBtn;
        private Button DeBtn;
        private PictureBox pictureBox4;
        private TextBox PerT;
        private Label label4;
        private ComboBox cmbSortOrder;
    }
}