using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.ComponentModel;

namespace JewelleryShop
{
    public partial class Customers : Form
    {
        private string ConString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers;";
        private DataTable customerTable;

        public Customers()
        {
            InitializeComponent();
            InitializeSortComboBox();
            LoadData();
        }

        private void InitializeSortComboBox()
        {
            cmbSortOrder.Items.Add("Normal (No Sorting)");
            cmbSortOrder.Items.Add("Ascending (A-Z)");
            cmbSortOrder.Items.Add("Descending (Z-A)");
            cmbSortOrder.SelectedIndex = 0;
            cmbSortOrder.SelectedIndexChanged += cmbSortOrder_SelectedIndexChanged;
        }

        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(ConString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Customer_List";

                    if (cmbSortOrder.SelectedItem != null)
                    {
                        switch (cmbSortOrder.SelectedItem.ToString())
                        {
                            case "Ascending (A-Z)":
                                query += " ORDER BY Item_Name ASC";
                                break;
                            case "Descending (Z-A)":
                                query += " ORDER BY Item_Name DESC";
                                break;
                        }
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    customerTable = new DataTable();
                    adapter.Fill(customerTable);

                    // Clear any existing sort and rebind
                    LDVG.DataSource = null;
                    LDVG.DataSource = customerTable;

                    // Set sort glyph
                    if (LDVG.Columns.Contains("Item_Name"))
                    {
                        LDVG.Columns["Item_Name"].HeaderCell.SortGlyphDirection =
                            cmbSortOrder.SelectedIndex == 1 ? SortOrder.Ascending :
                            cmbSortOrder.SelectedIndex == 2 ? SortOrder.Descending :
                            SortOrder.None;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void cmbSortOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Ite.Text) || string.IsNullOrWhiteSpace(Ph.Text) || string.IsNullOrWhiteSpace(Add.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(ConString))
                {
                    con.Open();
                    string query = "INSERT INTO Customer_List (Item_Name, Customer_phone, Address) VALUES (@item, @phone, @address)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@item", Ite.Text);
                    cmd.Parameters.AddWithValue("@phone", Ph.Text);
                    cmd.Parameters.AddWithValue("@address", Add.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Added Successfully");
                    LoadData();
                    ResetFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message);
            }
        }

        private void LDVG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Ite.Text = LDVG.Rows[e.RowIndex].Cells["Item_Name"].Value?.ToString() ?? "";
                Ph.Text = LDVG.Rows[e.RowIndex].Cells["Customer_phone"].Value?.ToString() ?? "";
                Add.Text = LDVG.Rows[e.RowIndex].Cells["Address"].Value?.ToString() ?? "";
            }
        }

        private void Uptb_Click(object sender, EventArgs e)
        {
            if (LDVG.SelectedRows.Count > 0)
            {
                try
                {
                    int id = Convert.ToInt32(LDVG.SelectedRows[0].Cells["Product_ID"].Value);

                    using (MySqlConnection conn = new MySqlConnection(ConString))
                    {
                        conn.Open();
                        string query = "UPDATE Customer_List SET Item_Name=@item, Customer_phone=@phone, Address=@address WHERE Product_ID=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@item", Ite.Text);
                        cmd.Parameters.AddWithValue("@phone", Ph.Text);
                        cmd.Parameters.AddWithValue("@address", Add.Text);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Updated Successfully.");
                        LoadData();
                        ResetFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating record: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to update.");
            }
        }

        private void Delbt_Click(object sender, EventArgs e)
        {
            if (LDVG.SelectedRows.Count > 0)
            {
                try
                {
                    int id = Convert.ToInt32(LDVG.SelectedRows[0].Cells["Product_ID"].Value);

                    using (MySqlConnection conn = new MySqlConnection(ConString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Customer_List WHERE Product_ID=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();

                        // Reset auto-increment
                        var resetCmd = new MySqlCommand("ALTER TABLE Customer_List AUTO_INCREMENT = 1", conn);
                        resetCmd.ExecuteNonQuery();

                        MessageBox.Show("Record Deleted Successfully.");
                        LoadData();
                        ResetFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }
        }

        private void Restb_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void ResetFields()
        {
            Ite.Text = "";
            Ph.Text = "";
            Add.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ItForm productsForm = new ItForm();
            productsForm.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Drawing code if needed
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Text changed event handler
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}