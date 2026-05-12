using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.ComponentModel;

namespace JewelleryShop
{
    public partial class InvForm : Form
    {
        private string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers;";
        private DataTable inventoryTable;

        public InvForm()
        {
            InitializeComponent();
            InitializeSortComboBox();
            InitializeEvents();
            LoadInventory();
            ConfigureDataGridView();
        }

        private void InitializeSortComboBox()
        {
            cmbSortOrder.Items.Add("Normal (No Sorting)");
            cmbSortOrder.Items.Add("Name (A-Z)");
            cmbSortOrder.Items.Add("Name (Z-A)");
            cmbSortOrder.Items.Add("Price (Low-High)");
            cmbSortOrder.Items.Add("Price (High-Low)");
            cmbSortOrder.SelectedIndex = 0;
            cmbSortOrder.SelectedIndexChanged += cmbSortOrder_SelectedIndexChanged;
        }

        private void InitializeEvents()
        {
            prcTb.TextChanged += prcTb_TextChanged;
            Pt.TextChanged += Pt_TextChanged;
            prcTb.Leave += prcTb_Leave;
            Pt.Leave += Pt_Leave;
        }

        private void ConfigureDataGridView()
        {
            InDVG.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            InDVG.MultiSelect = false;
            InDVG.ReadOnly = true;
            InDVG.AllowUserToAddRows = false;
            InDVG.RowHeadersVisible = false;
        }

        private void LoadInventory()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "SELECT * FROM Inventory";

                    if (cmbSortOrder.SelectedItem != null)
                    {
                        switch (cmbSortOrder.SelectedItem.ToString())
                        {
                            case "Name (A-Z)":
                                query += " ORDER BY Item_Name ASC";
                                break;
                            case "Name (Z-A)":
                                query += " ORDER BY Item_Name DESC";
                                break;
                            case "Price (Low-High)":
                                query += " ORDER BY Price ASC";
                                break;
                            case "Price (High-Low)":
                                query += " ORDER BY Price DESC";
                                break;
                        }
                    }

                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    inventoryTable = new DataTable();
                    da.Fill(inventoryTable);
                    InDVG.DataSource = inventoryTable;

                    // Format columns
                    if (InDVG.Columns.Contains("Price"))
                    {
                        InDVG.Columns["Price"].DefaultCellStyle.Format = "N2";
                        InDVG.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    if (InDVG.Columns.Contains("Price_perTola"))
                    {
                        InDVG.Columns["Price_perTola"].DefaultCellStyle.Format = "N2";
                        InDVG.Columns["Price_perTola"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }

                    // Set sort glyph
                    if (InDVG.Columns.Contains("Item_Name") && InDVG.Columns.Contains("Price"))
                    {
                        string sortOption = cmbSortOrder.SelectedItem.ToString();
                        InDVG.Columns["Item_Name"].HeaderCell.SortGlyphDirection =
                            sortOption.Contains("Name (A-Z)") ? SortOrder.Ascending :
                            sortOption.Contains("Name (Z-A)") ? SortOrder.Descending :
                            SortOrder.None;

                        InDVG.Columns["Price"].HeaderCell.SortGlyphDirection =
                            sortOption.Contains("Price (Low-High)") ? SortOrder.Ascending :
                            sortOption.Contains("Price (High-Low)") ? SortOrder.Descending :
                            SortOrder.None;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory: {ex.Message}");
            }
        }

        private void cmbSortOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private bool ValidatePrice(string input, out decimal result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            string cleanInput = input.Replace("$", "").Replace("€", "").Replace("£", "").Replace(" ", "");
            cleanInput = cleanInput.Replace(',', '.');

            // Handle multiple decimal points
            int dotCount = cleanInput.Count(c => c == '.');
            if (dotCount > 1)
            {
                int lastDot = cleanInput.LastIndexOf('.');
                cleanInput = cleanInput.Substring(0, lastDot).Replace(".", "") + cleanInput.Substring(lastDot);
            }

            return decimal.TryParse(cleanInput, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
        }

        private void SBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = @"INSERT INTO Inventory 
                                    (Item_Name, Material_Type, Product_Type, Karat, Quantity, Price, Price_perTola) 
                                    VALUES (@name, @material, @type, @karat, @qty, @price, @ppt)";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    AddCommonParameters(cmd, int.Parse(Qty.Text),
                                      decimal.Parse(prcTb.Text),
                                      decimal.Parse(Pt.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item Saved Successfully!");
                    LoadInventory();
                    ResetFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving item: {ex.Message}");
            }
        }

        private void UBtn_Click(object sender, EventArgs e)
        {
            if (InDVG.CurrentRow == null || InDVG.CurrentRow.Cells["Item_ID"].Value == null)
            {
                MessageBox.Show("Please select an item to update.");
                return;
            }

            if (!ValidateInputs()) return;

            int id = Convert.ToInt32(InDVG.CurrentRow.Cells["Item_ID"].Value);
            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = @"UPDATE Inventory SET 
                                    Item_Name=@name, 
                                    Material_Type=@material, 
                                    Product_Type=@type, 
                                    Karat=@karat, 
                                    Quantity=@qty, 
                                    Price=@price, 
                                    Price_perTola=@ppt 
                                    WHERE Item_ID=@id";

                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    AddCommonParameters(cmd, int.Parse(Qty.Text),
                                      decimal.Parse(prcTb.Text),
                                      decimal.Parse(Pt.Text));

                    int rowsAffected = cmd.ExecuteNonQuery();
                    MessageBox.Show(rowsAffected > 0 ? "Item Updated Successfully!" : "No records updated.");
                    LoadInventory();
                    ResetFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating item: {ex.Message}");
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(ItName.Text))
            {
                MessageBox.Show("Please enter an item name.");
                return false;
            }

            if (!int.TryParse(Qty.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Invalid Quantity. Please enter a valid positive whole number.");
                return false;
            }

            if (!ValidatePrice(prcTb.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Invalid Price. Please enter a valid positive decimal number.");
                return false;
            }

            if (!ValidatePrice(Pt.Text, out decimal pricePerTola) || pricePerTola <= 0)
            {
                MessageBox.Show("Invalid Price per Tola. Please enter a valid positive decimal number.");
                return false;
            }

            return true;
        }

        private void AddCommonParameters(MySqlCommand cmd, int quantity, decimal price, decimal pricePerTola)
        {
            cmd.Parameters.AddWithValue("@name", ItName.Text);
            cmd.Parameters.AddWithValue("@material", TypeCb.Text);
            cmd.Parameters.AddWithValue("@type", CatCb.Text);
            cmd.Parameters.AddWithValue("@karat", Carat.Text);
            cmd.Parameters.AddWithValue("@qty", quantity);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@ppt", pricePerTola);
        }

        private void DBtn_Click(object sender, EventArgs e)
        {
            if (InDVG.CurrentRow == null || InDVG.CurrentRow.Cells["Item_ID"].Value == null)
            {
                MessageBox.Show("Please select an item to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this item?", "Confirm Delete",
                MessageBoxButtons.YesNo) == DialogResult.No) return;

            int id = Convert.ToInt32(InDVG.CurrentRow.Cells["Item_ID"].Value);
            try
            {
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "DELETE FROM Inventory WHERE Item_ID=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    MessageBox.Show(rowsAffected > 0 ? "Item Deleted Successfully!" : "No records deleted.");
                    LoadInventory();
                    ResetFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting item: {ex.Message}");
            }
        }

        private void ResetFields()
        {
            ItName.Text = "";
            TypeCb.SelectedIndex = -1;
            CatCb.SelectedIndex = -1;
            Carat.Text = "";
            Qty.Text = "";
            prcTb.Text = "";
            Pt.Text = "";
        }

        private void InDVG_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !InDVG.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = InDVG.Rows[e.RowIndex];
                ItName.Text = row.Cells["Item_Name"].Value?.ToString() ?? "";
                TypeCb.Text = row.Cells["Material_Type"].Value?.ToString() ?? "";
                CatCb.Text = row.Cells["Product_Type"].Value?.ToString() ?? "";
                Carat.Text = row.Cells["Karat"].Value?.ToString() ?? "";
                Qty.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
                prcTb.Text = row.Cells["Price"].Value?.ToString() ?? "";
                Pt.Text = row.Cells["Price_perTola"].Value?.ToString() ?? "";
            }
        }

        private void prcTb_TextChanged(object sender, EventArgs e) { }
        private void Pt_TextChanged(object sender, EventArgs e) { }

        private void prcTb_Leave(object sender, EventArgs e)
        {
            if (ValidatePrice(prcTb.Text, out decimal price))
            {
                prcTb.Text = price.ToString("N2");
            }
        }

        private void Pt_Leave(object sender, EventArgs e)
        {
            if (ValidatePrice(Pt.Text, out decimal ppt))
            {
                Pt.Text = ppt.ToString("N2");
            }
        }

        private void RBtn_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void label5_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            new Manager().Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}