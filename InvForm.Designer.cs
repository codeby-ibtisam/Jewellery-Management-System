namespace JewelleryShop
{
    partial class InvForm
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            cmbSortOrder = new ComboBox();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            UBtn = new Button();
            DBtn = new Button();
            SBtn = new Button();
            Pt = new TextBox();
            PricePerTolaTb = new Label();
            pictureBox2 = new PictureBox();
            CatCb = new ComboBox();
            TypeCb = new ComboBox();
            PriceTb = new Label();
            prcTb = new TextBox();
            QuantityTb = new Label();
            Qty = new TextBox();
            InDVG = new DataGridView();
            KaratTb = new Label();
            Carat = new TextBox();
            JewelleryTypeTb = new Label();
            MaterialTypeTb = new Label();
            ItemNameTb = new Label();
            ItName = new TextBox();
            pictureBox4 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InDVG).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LemonChiffon;
            panel1.Controls.Add(cmbSortOrder);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(UBtn);
            panel1.Controls.Add(DBtn);
            panel1.Controls.Add(SBtn);
            panel1.Controls.Add(Pt);
            panel1.Controls.Add(PricePerTolaTb);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(CatCb);
            panel1.Controls.Add(TypeCb);
            panel1.Controls.Add(PriceTb);
            panel1.Controls.Add(prcTb);
            panel1.Controls.Add(QuantityTb);
            panel1.Controls.Add(Qty);
            panel1.Controls.Add(InDVG);
            panel1.Controls.Add(KaratTb);
            panel1.Controls.Add(Carat);
            panel1.Controls.Add(JewelleryTypeTb);
            panel1.Controls.Add(MaterialTypeTb);
            panel1.Controls.Add(ItemNameTb);
            panel1.Controls.Add(ItName);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(797, 413);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // cmbSortOrder
            // 
            cmbSortOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbSortOrder.FormattingEnabled = true;
            cmbSortOrder.Location = new Point(558, 123);
            cmbSortOrder.Name = "cmbSortOrder";
            cmbSortOrder.Size = new Size(121, 23);
            cmbSortOrder.TabIndex = 62;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._4034233;
            pictureBox1.Location = new Point(762, 384);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(32, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 57;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Orange;
            label5.Location = new Point(771, 4);
            label5.Name = "label5";
            label5.Size = new Size(23, 24);
            label5.TabIndex = 56;
            label5.Text = "X";
            label5.Click += label5_Click_1;
            // 
            // UBtn
            // 
            UBtn.BackColor = Color.DarkOrange;
            UBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UBtn.ForeColor = Color.AntiqueWhite;
            UBtn.Location = new Point(413, 356);
            UBtn.Name = "UBtn";
            UBtn.Size = new Size(92, 33);
            UBtn.TabIndex = 55;
            UBtn.Text = "Update";
            UBtn.UseVisualStyleBackColor = false;
            UBtn.Click += UBtn_Click;
            // 
            // DBtn
            // 
            DBtn.BackColor = Color.DarkOrange;
            DBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DBtn.ForeColor = Color.AntiqueWhite;
            DBtn.Location = new Point(511, 356);
            DBtn.Name = "DBtn";
            DBtn.Size = new Size(92, 33);
            DBtn.TabIndex = 54;
            DBtn.Text = "Delete";
            DBtn.UseVisualStyleBackColor = false;
            DBtn.Click += DBtn_Click;
            // 
            // SBtn
            // 
            SBtn.BackColor = Color.DarkOrange;
            SBtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SBtn.ForeColor = Color.AntiqueWhite;
            SBtn.Location = new Point(313, 356);
            SBtn.Name = "SBtn";
            SBtn.Size = new Size(92, 33);
            SBtn.TabIndex = 52;
            SBtn.Text = "Save";
            SBtn.UseVisualStyleBackColor = false;
            SBtn.Click += SBtn_Click;
            // 
            // Pt
            // 
            Pt.BackColor = Color.AntiqueWhite;
            Pt.Font = new Font("Segoe UI", 9F);
            Pt.ForeColor = Color.DarkOrange;
            Pt.Location = new Point(21, 334);
            Pt.Name = "Pt";
            Pt.Size = new Size(170, 23);
            Pt.TabIndex = 51;
            // 
            // PricePerTolaTb
            // 
            PricePerTolaTb.AutoSize = true;
            PricePerTolaTb.Font = new Font("Segoe UI", 9F);
            PricePerTolaTb.ForeColor = Color.DarkOrange;
            PricePerTolaTb.Location = new Point(21, 316);
            PricePerTolaTb.Name = "PricePerTolaTb";
            PricePerTolaTb.Size = new Size(78, 15);
            PricePerTolaTb.TabIndex = 50;
            PricePerTolaTb.Text = "Price per Tola";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Gold_Tork_from_the_Karagodeuashkh_Kurgan_Inventory_number_Ci1727_1_69_Size_19_8h10_2_Photoroom;
            pictureBox2.Location = new Point(359, 41);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(79, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 49;
            pictureBox2.TabStop = false;
            // 
            // CatCb
            // 
            CatCb.Font = new Font("Segoe UI", 9F);
            CatCb.ForeColor = Color.DarkOrange;
            CatCb.FormattingEnabled = true;
            CatCb.Items.AddRange(new object[] { "Earning", "Necklace ", "Ring" });
            CatCb.Location = new Point(21, 142);
            CatCb.Name = "CatCb";
            CatCb.Size = new Size(121, 23);
            CatCb.TabIndex = 48;
            CatCb.Text = "Catagories";
            // 
            // TypeCb
            // 
            TypeCb.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TypeCb.ForeColor = Color.DarkOrange;
            TypeCb.FormattingEnabled = true;
            TypeCb.Items.AddRange(new object[] { "Gold", "Silver", "Diamond" });
            TypeCb.Location = new Point(21, 92);
            TypeCb.Name = "TypeCb";
            TypeCb.Size = new Size(121, 23);
            TypeCb.TabIndex = 47;
            TypeCb.Text = "Types";
            // 
            // PriceTb
            // 
            PriceTb.AutoSize = true;
            PriceTb.Font = new Font("Segoe UI", 9F);
            PriceTb.ForeColor = Color.DarkOrange;
            PriceTb.Location = new Point(21, 258);
            PriceTb.Name = "PriceTb";
            PriceTb.Size = new Size(33, 15);
            PriceTb.TabIndex = 42;
            PriceTb.Text = "Price";
            // 
            // prcTb
            // 
            prcTb.BackColor = Color.AntiqueWhite;
            prcTb.Font = new Font("Segoe UI", 9F);
            prcTb.ForeColor = Color.DarkOrange;
            prcTb.Location = new Point(21, 276);
            prcTb.Name = "prcTb";
            prcTb.Size = new Size(170, 23);
            prcTb.TabIndex = 41;
            // 
            // QuantityTb
            // 
            QuantityTb.AutoSize = true;
            QuantityTb.Font = new Font("Segoe UI", 9F);
            QuantityTb.ForeColor = Color.DarkOrange;
            QuantityTb.Location = new Point(21, 214);
            QuantityTb.Name = "QuantityTb";
            QuantityTb.Size = new Size(53, 15);
            QuantityTb.TabIndex = 40;
            QuantityTb.Text = "Quantity";
            // 
            // Qty
            // 
            Qty.BackColor = Color.AntiqueWhite;
            Qty.Font = new Font("Segoe UI", 9F);
            Qty.ForeColor = Color.DarkOrange;
            Qty.Location = new Point(21, 232);
            Qty.Name = "Qty";
            Qty.Size = new Size(138, 23);
            Qty.TabIndex = 39;
            // 
            // InDVG
            // 
            InDVG.BackgroundColor = Color.White;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            InDVG.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            InDVG.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            InDVG.DefaultCellStyle = dataGridViewCellStyle5;
            InDVG.Location = new Point(224, 152);
            InDVG.Name = "InDVG";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            InDVG.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            InDVG.Size = new Size(455, 198);
            InDVG.TabIndex = 33;
            // 
            // KaratTb
            // 
            KaratTb.AutoSize = true;
            KaratTb.Font = new Font("Segoe UI", 9F);
            KaratTb.ForeColor = Color.DarkOrange;
            KaratTb.Location = new Point(21, 169);
            KaratTb.Name = "KaratTb";
            KaratTb.Size = new Size(34, 15);
            KaratTb.TabIndex = 32;
            KaratTb.Text = "Karat";
            // 
            // Carat
            // 
            Carat.BackColor = Color.AntiqueWhite;
            Carat.Font = new Font("Segoe UI", 9F);
            Carat.ForeColor = Color.DarkOrange;
            Carat.Location = new Point(21, 187);
            Carat.Name = "Carat";
            Carat.Size = new Size(170, 23);
            Carat.TabIndex = 31;
            // 
            // JewelleryTypeTb
            // 
            JewelleryTypeTb.AutoSize = true;
            JewelleryTypeTb.Font = new Font("Segoe UI", 9F);
            JewelleryTypeTb.ForeColor = Color.DarkOrange;
            JewelleryTypeTb.Location = new Point(21, 124);
            JewelleryTypeTb.Name = "JewelleryTypeTb";
            JewelleryTypeTb.Size = new Size(82, 15);
            JewelleryTypeTb.TabIndex = 30;
            JewelleryTypeTb.Text = "Jewellery Type";
            // 
            // MaterialTypeTb
            // 
            MaterialTypeTb.AutoSize = true;
            MaterialTypeTb.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            MaterialTypeTb.ForeColor = Color.DarkOrange;
            MaterialTypeTb.Location = new Point(21, 75);
            MaterialTypeTb.Name = "MaterialTypeTb";
            MaterialTypeTb.Size = new Size(87, 16);
            MaterialTypeTb.TabIndex = 27;
            MaterialTypeTb.Text = "Material Type";
            // 
            // ItemNameTb
            // 
            ItemNameTb.AutoSize = true;
            ItemNameTb.Font = new Font("Century Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ItemNameTb.ForeColor = Color.DarkOrange;
            ItemNameTb.Location = new Point(21, 24);
            ItemNameTb.Name = "ItemNameTb";
            ItemNameTb.Size = new Size(72, 16);
            ItemNameTb.TabIndex = 25;
            ItemNameTb.Text = "Item Name";
            // 
            // ItName
            // 
            ItName.BackColor = Color.AntiqueWhite;
            ItName.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ItName.ForeColor = Color.DarkOrange;
            ItName.Location = new Point(21, 46);
            ItName.Name = "ItName";
            ItName.Size = new Size(138, 23);
            ItName.TabIndex = 24;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.images_Photoroom__1_;
            pictureBox4.Location = new Point(283, 97);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(79, 49);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 23;
            pictureBox4.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkOrange;
            label2.Location = new Point(359, 113);
            label2.Name = "label2";
            label2.Size = new Size(107, 25);
            label2.TabIndex = 22;
            label2.Text = "Inventory";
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
            // InvForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrange;
            ClientSize = new Size(820, 438);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "InvForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "InvForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)InDVG).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button UBtn;
        private Button DBtn;
        private Button SBtn;
        private TextBox Pt;
        private Label PricePerTolaTb;
        private PictureBox pictureBox2;
        private ComboBox CatCb;
        private ComboBox TypeCb;
        private Label PriceTb;
        private TextBox prcTb;
        private Label QuantityTb;
        private TextBox Qty;
        private DataGridView InDVG;
        private Label KaratTb;
        private TextBox Carat;
        private Label JewelleryTypeTb;
        private Label MaterialTypeTb;
        private Label ItemNameTb;
        private TextBox ItName;
        private PictureBox pictureBox4;
        private Label label2;
        private Label label1;
        private Label label5;
        private PictureBox pictureBox1;
        private ComboBox cmbSortOrder;
    }
}