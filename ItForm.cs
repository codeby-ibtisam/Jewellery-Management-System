using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.ComponentModel;

namespace JewelleryShop
{
    public partial class ItForm : Form
    {
        private string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers;";
        private DataTable productsTable;

        public ItForm()
        {
            InitializeComponent();
            InitializeSortComboBox();
            Populate();
            IteDGV.CellClick += IteDGV_CellContentClick; // Properly wire the event handler
        }

        private void InitializeSortComboBox()
        {
            cmbSortOrder.Items.Add("Normal (No Sorting)");
            cmbSortOrder.Items.Add("Name (A-Z)");
            cmbSortOrder.Items.Add("Name (Z-A)");
            cmbSortOrder.Items.Add("Price (Low-High)");
            cmbSortOrder.Items.Add("Price (High-Low)");
            cmbSortOrder.Items.Add("Quantity (Low-High)");
            cmbSortOrder.Items.Add("Quantity (High-Low)");
            cmbSortOrder.SelectedIndex = 0;
            cmbSortOrder.SelectedIndexChanged += cmbSortOrder_SelectedIndexChanged;
        }

        private void Populate()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "SELECT * FROM Products";

                    if (cmbSortOrder.SelectedItem != null)
                    {
                        switch (cmbSortOrder.SelectedItem.ToString())
                        {
                            case "Name (A-Z)": query += " ORDER BY Item_Name ASC"; break;
                            case "Name (Z-A)": query += " ORDER BY Item_Name DESC"; break;
                            case "Price (Low-High)": query += " ORDER BY Price ASC"; break;
                            case "Price (High-Low)": query += " ORDER BY Price DESC"; break;
                            case "Quantity (Low-High)": query += " ORDER BY Quantity ASC"; break;
                            case "Quantity (High-Low)": query += " ORDER BY Quantity DESC"; break;
                        }
                    }

                    MySqlDataAdapter sda = new MySqlDataAdapter(query, con);
                    productsTable = new DataTable();
                    sda.Fill(productsTable);

                    // Add display numbers
                    productsTable.Columns.Add("DisplayNo", typeof(int));
                    for (int i = 0; i < productsTable.Rows.Count; i++)
                        productsTable.Rows[i]["DisplayNo"] = i + 1;

                    IteDGV.DataSource = productsTable;

                    // Configure columns
                    IteDGV.Columns["DisplayNo"].DisplayIndex = 0;
                    IteDGV.Columns["Product_ID"].Visible = false;

                    if (IteDGV.Columns.Contains("Price"))
                    {
                        IteDGV.Columns["Price"].DefaultCellStyle.Format = "N2";
                        IteDGV.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (IteDGV.Columns.Contains("Price_per_Tola"))
                    {
                        IteDGV.Columns["Price_per_Tola"].DefaultCellStyle.Format = "N2";
                        IteDGV.Columns["Price_per_Tola"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    if (IteDGV.Columns.Contains("Quantity"))
                        IteDGV.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                    UpdateSortGlyphs();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void UpdateSortGlyphs()
        {
            if (cmbSortOrder.SelectedItem == null) return;

            string sortOption = cmbSortOrder.SelectedItem.ToString();

            // Reset all sort indicators
            foreach (DataGridViewColumn col in IteDGV.Columns)
                col.HeaderCell.SortGlyphDirection = SortOrder.None;

            // Set appropriate sort indicator
            if (sortOption.Contains("Name") && IteDGV.Columns.Contains("Item_Name"))
            {
                IteDGV.Columns["Item_Name"].HeaderCell.SortGlyphDirection =
                    sortOption.Contains("(A-Z)") ? SortOrder.Ascending : SortOrder.Descending;
            }
            else if (sortOption.Contains("Price") && IteDGV.Columns.Contains("Price"))
            {
                IteDGV.Columns["Price"].HeaderCell.SortGlyphDirection =
                    sortOption.Contains("(Low-High)") ? SortOrder.Ascending : SortOrder.Descending;
            }
            else if (sortOption.Contains("Quantity") && IteDGV.Columns.Contains("Quantity"))
            {
                IteDGV.Columns["Quantity"].HeaderCell.SortGlyphDirection =
                    sortOption.Contains("(Low-High)") ? SortOrder.Ascending : SortOrder.Descending;
            }
        }

        private void cmbSortOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            Populate();
        }

        private void IteDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || IteDGV.Rows[e.RowIndex].IsNewRow) return;

            DataGridViewRow row = IteDGV.Rows[e.RowIndex];
            Itemtb.Text = row.Cells["Item_Name"]?.Value?.ToString() ?? "";
            Catcb.Text = row.Cells["Category"]?.Value?.ToString() ?? "";
            Typecb.Text = row.Cells["Type"]?.Value?.ToString() ?? "";
            Pricetb.Text = row.Cells["Price"]?.Value?.ToString() ?? "0";
            Qtytb.Text = row.Cells["Quantity"]?.Value?.ToString() ?? "0";
            PerT.Text = row.Cells["Price_per_Tola"]?.Value?.ToString() ?? "0";
        }

        private void SaBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Itemtb.Text) || string.IsNullOrWhiteSpace(Pricetb.Text) ||
                string.IsNullOrWhiteSpace(Qtytb.Text) || string.IsNullOrWhiteSpace(PerT.Text))
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            if (!decimal.TryParse(Pricetb.Text, out decimal price) ||
                !int.TryParse(Qtytb.Text, out int qty) ||
                !decimal.TryParse(PerT.Text, out decimal perT))
            {
                MessageBox.Show("Please enter valid numeric values");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = @"INSERT INTO Products (Item_Name, Category, Type, Price, Quantity, Price_per_Tola)
                                     VALUES (@item, @cat, @type, @price, @qty, @perT)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@item", Itemtb.Text);
                    cmd.Parameters.AddWithValue("@cat", Catcb.Text);
                    cmd.Parameters.AddWithValue("@type", Typecb.Text);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@perT", perT);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item saved successfully");
                    Populate();
                    Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving item: " + ex.Message);
            }
        }

        private void UpBtn_Click(object sender, EventArgs e)
        {
            if (IteDGV.CurrentRow?.Cells["Product_ID"].Value == null)
            {
                MessageBox.Show("Please select an item to update");
                return;
            }

            if (!decimal.TryParse(Pricetb.Text, out decimal price) ||
                !int.TryParse(Qtytb.Text, out int qty) ||
                !decimal.TryParse(PerT.Text, out decimal perT))
            {
                MessageBox.Show("Please enter valid numeric values");
                return;
            }

            int id = Convert.ToInt32(IteDGV.CurrentRow.Cells["Product_ID"].Value);
            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = @"UPDATE Products SET 
                                    Item_Name=@item, Category=@cat, Type=@type, 
                                    Price=@price, Quantity=@qty, Price_per_Tola=@perT 
                                    WHERE Product_ID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@item", Itemtb.Text);
                    cmd.Parameters.AddWithValue("@cat", Catcb.Text);
                    cmd.Parameters.AddWithValue("@type", Typecb.Text);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@perT", perT);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item updated successfully");
                    Populate();
                    Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating item: " + ex.Message);
            }
        }

        private void DeBtn_Click(object sender, EventArgs e)
        {
            if (IteDGV.CurrentRow?.Cells["Product_ID"].Value == null)
            {
                MessageBox.Show("Please select an item to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            int id = Convert.ToInt32(IteDGV.CurrentRow.Cells["Product_ID"].Value);
            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "DELETE FROM Products WHERE Product_ID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item deleted successfully");
                    Populate();
                    Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting item: " + ex.Message);
            }
        }

        private void Reset()
        {
            Itemtb.Text = "";
            Catcb.SelectedIndex = -1;
            Typecb.SelectedIndex = -1;
            Pricetb.Text = "";
            Qtytb.Text = "";
            PerT.Text = "";
        }

        private void ReBtn_Click(object sender, EventArgs e) => Reset();

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void label5_Click(object sender, EventArgs e) => Application.Exit();

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            new Customers().Show();
            this.Close();
        }
    }
}