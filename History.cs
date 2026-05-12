using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JewelleryShop
{
    public partial class History : Form
    {
        private string connStr = "server=localhost;user=root;password=fezanchaudhry;database=GULFISHAN_JEWELLERS;";

        public History()
        {
            InitializeComponent();

            // Event subscriptions
            this.Load += History_Load;
            S1.Click += S1_Click;              // Search button click
            label5.Click += label5_Click;      // Exit label click
            pictureBox4.Click += pictureBox4_Click; // Back button click
            HistoryDGV.CellContentClick += HistoryDGV_CellContentClick;
            panel1.Paint += panel1_Paint;
        }

        // 🔹 Exit app
        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 🔹 Back to billing form
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Billing billing = new Billing();
            billing.Show();
            this.Close();
        }

        // 🔹 Load all orders into HistoryDGV on form load or as needed
        private void LoadAllOrders()
        {
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            Order_ID,
                            Customer_Name,
                            Product_Name,
                            Product_Type,
                            Karat,
                            Quantity,
                            Price,
                            Total_Price,
                            Order_Date
                        FROM 
                            FinalOrders";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        HistoryDGV.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 🔹 Called on form load - loads all orders by default
        private void History_Load(object sender, EventArgs e)
        {
            LoadAllOrders();
        }

        // 🔹 Search orders by Order ID (assumes Order_ID is a string or varchar in DB)
        private void S1_Click(object sender, EventArgs e)
        {
            string orderIdInput = TxtSearchOrderId.Text.Trim();

            if (string.IsNullOrEmpty(orderIdInput))
            {
                MessageBox.Show("Please enter an Order ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                try
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            Order_ID,
                            Customer_Name,
                            Product_Name,
                            Product_Type,
                            Karat,
                            Quantity,
                            Price,
                            Total_Price,
                            Order_Date
                        FROM 
                            FinalOrders
                        WHERE 
                            Order_ID = @OrderID;";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderIdInput);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("No order found with this Order ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                HistoryDGV.DataSource = null;
                            }
                            else
                            {
                                HistoryDGV.DataSource = null; // Clear before assigning new source
                                HistoryDGV.DataSource = dt;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Optional: DataGridView cell click event handler
        private void HistoryDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Add custom logic here if you want to respond to cell clicks
        }

        // Optional: Custom paint event handler for panel1
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Add custom paint logic here if needed
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            Billing Billing = new Billing();
            Billing.Show();
            this.Close(); // Clos
        }
    }
    }

