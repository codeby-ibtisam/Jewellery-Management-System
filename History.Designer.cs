namespace JewelleryShop
{
    partial class History
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            ItemNameTb = new Label();
            TxtSearchOrderId = new TextBox();
            S1 = new Button();
            HistoryDGV = new DataGridView();
            label5 = new Label();
            pictureBox4 = new PictureBox();
            Show = new Button();
            Sub = new Button();
            pictureBox2 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)HistoryDGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LemonChiffon;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(ItemNameTb);
            panel1.Controls.Add(TxtSearchOrderId);
            panel1.Controls.Add(S1);
            panel1.Controls.Add(HistoryDGV);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(Show);
            panel1.Controls.Add(Sub);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(826, 396);
            panel1.TabIndex = 13;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkOrange;
            label1.Location = new Point(374, 34);
            label1.Name = "label1";
            label1.Size = new Size(78, 25);
            label1.TabIndex = 79;
            label1.Text = "History";
            // 
            // ItemNameTb
            // 
            ItemNameTb.AutoSize = true;
            ItemNameTb.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ItemNameTb.ForeColor = Color.DarkOrange;
            ItemNameTb.Location = new Point(13, 17);
            ItemNameTb.Name = "ItemNameTb";
            ItemNameTb.Size = new Size(72, 19);
            ItemNameTb.TabIndex = 78;
            ItemNameTb.Text = "Order ID";
            // 
            // TxtSearchOrderId
            // 
            TxtSearchOrderId.Location = new Point(13, 39);
            TxtSearchOrderId.Name = "TxtSearchOrderId";
            TxtSearchOrderId.Size = new Size(150, 23);
            TxtSearchOrderId.TabIndex = 65;
            // 
            // S1
            // 
            S1.BackColor = Color.DarkOrange;
            S1.ForeColor = Color.MistyRose;
            S1.Location = new Point(169, 39);
            S1.Name = "S1";
            S1.Size = new Size(100, 25);
            S1.TabIndex = 74;
            S1.Text = "Search";
            S1.UseVisualStyleBackColor = false;
            // 
            // HistoryDGV
            // 
            HistoryDGV.BackgroundColor = Color.White;
            HistoryDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            HistoryDGV.Location = new Point(108, 76);
            HistoryDGV.Name = "HistoryDGV";
            HistoryDGV.Size = new Size(621, 300);
            HistoryDGV.TabIndex = 75;
            HistoryDGV.CellContentClick += HistoryDGV_CellContentClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.PaleGoldenrod;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkOrange;
            label5.Location = new Point(805, 3);
            label5.Name = "label5";
            label5.Size = new Size(18, 20);
            label5.TabIndex = 76;
            label5.Text = "X";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources._4034233;
            pictureBox4.Location = new Point(796, 365);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(27, 28);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 77;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click_1;
            // 
            // Show
            // 
            Show.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Show.Location = new Point(589, 399);
            Show.Name = "Show";
            Show.Size = new Size(75, 23);
            Show.TabIndex = 64;
            Show.Text = "Show";
            Show.UseVisualStyleBackColor = true;
            // 
            // Sub
            // 
            Sub.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Sub.Location = new Point(670, 399);
            Sub.Name = "Sub";
            Sub.Size = new Size(75, 23);
            Sub.TabIndex = 45;
            Sub.Text = "Submit";
            Sub.UseVisualStyleBackColor = true;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.images__2__Photoroom;
            pictureBox2.Location = new Point(741, 438);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 26);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 39;
            pictureBox2.TabStop = false;
            // 
            // History
            // 
            BackColor = Color.DarkOrange;
            ClientSize = new Size(850, 420);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "History";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "History";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)HistoryDGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }
        private Panel panel1;
        private TextBox TxtSearchOrderId;
        private Button S1;
        private DataGridView HistoryDGV;
        private Label label5;
        private PictureBox pictureBox4;
        private Button Show;
        private Button Sub;
        private PictureBox pictureBox2;
        private Label label1;
        private Label ItemNameTb;
    }
}
