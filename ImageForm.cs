using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.ComponentModel;

namespace JewelleryShop
{
    public partial class ImageForm : Form
    {
        private int selectedCustomerId = 0;
        private DataTable customerTable;

        public ImageForm()
        {
            InitializeComponent();
            InitializeSortComboBox();
        }

        private void InitializeSortComboBox()
        {
            cmbSortOrder.Items.Add("Normal (No Sorting)");
            cmbSortOrder.Items.Add("Ascending (A-Z)");
            cmbSortOrder.Items.Add("Descending (Z-A)");
            cmbSortOrder.SelectedIndex = 0;
            cmbSortOrder.SelectedIndexChanged += cmbSortOrder_SelectedIndexChanged;
        }

        private void ImageForm_Load(object sender, EventArgs e)
        {
            CustomerDGV.CellClick += CustomerDGV_CellClick;
            Populate();
        }

        private void Populate()
        {
            try
            {
                string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "SELECT * FROM Customer";

                    if (cmbSortOrder.SelectedItem != null)
                    {
                        switch (cmbSortOrder.SelectedItem.ToString())
                        {
                            case "Ascending (A-Z)":
                                query += " ORDER BY Name ASC";
                                break;
                            case "Descending (Z-A)":
                                query += " ORDER BY Name DESC";
                                break;
                        }
                    }

                    MySqlDataAdapter sda = new MySqlDataAdapter(query, con);
                    customerTable = new DataTable();
                    sda.Fill(customerTable);

                    // Add a display sequence number column
                    customerTable.Columns.Add("No.", typeof(int));
                    for (int i = 0; i < customerTable.Rows.Count; i++)
                    {
                        customerTable.Rows[i]["No."] = i + 1;
                    }

                    // Clear any existing sort and rebind
                    CustomerDGV.DataSource = null;
                    CustomerDGV.DataSource = customerTable;

                    // Set sort glyph and column visibility
                    if (CustomerDGV.Columns.Contains("Name"))
                    {
                        CustomerDGV.Columns["Name"].HeaderCell.SortGlyphDirection =
                            cmbSortOrder.SelectedIndex == 1 ? SortOrder.Ascending :
                            cmbSortOrder.SelectedIndex == 2 ? SortOrder.Descending :
                            SortOrder.None;
                    }

                    CustomerDGV.Columns["No."].DisplayIndex = 0;
                    CustomerDGV.Columns["Customer_ID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message);
            }
        }

        private void cmbSortOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            Populate();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(contact.Text))
            {
                MessageBox.Show("Please fill at least Name and Contact fields.");
                return;
            }

            try
            {
                string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "INSERT INTO Customer(Name, Contact, Email, CNIC) VALUES (@Name, @Contact, @Email, @CNIC)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", name.Text);
                    cmd.Parameters.AddWithValue("@Contact", contact.Text);
                    cmd.Parameters.AddWithValue("@Email", email.Text);
                    cmd.Parameters.AddWithValue("@CNIC", cnic.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Saved Successfully!");
                    Populate();
                    Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving customer: " + ex.Message);
            }
        }

        private void CustomerDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = CustomerDGV.Rows[e.RowIndex];

            name.Text = row.Cells["Name"].Value?.ToString() ?? "";
            contact.Text = row.Cells["Contact"].Value?.ToString() ?? "";
            email.Text = row.Cells["Email"].Value?.ToString() ?? "";
            cnic.Text = row.Cells["CNIC"].Value?.ToString() ?? "";

            if (int.TryParse(row.Cells["Customer_ID"].Value?.ToString(), out int id))
            {
                selectedCustomerId = id;
            }
            else
            {
                selectedCustomerId = 0;
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer to update.");
                return;
            }

            try
            {
                string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "UPDATE Customer SET Name=@Name, Contact=@Contact, Email=@Email, CNIC=@CNIC WHERE Customer_ID=@ID";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", name.Text);
                    cmd.Parameters.AddWithValue("@Contact", contact.Text);
                    cmd.Parameters.AddWithValue("@Email", email.Text);
                    cmd.Parameters.AddWithValue("@CNIC", cnic.Text);
                    cmd.Parameters.AddWithValue("@ID", selectedCustomerId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Updated Successfully!");
                    Populate();
                    Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                    using (MySqlConnection con = new MySqlConnection(conString))
                    {
                        con.Open();
                        string query = "DELETE FROM Customer WHERE Customer_ID=@ID";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@ID", selectedCustomerId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Customer Deleted Successfully!");
                        Populate();
                        Reset();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting customer: " + ex.Message);
                }
            }
        }

        private void Reset()
        {
            name.Text = "";
            contact.Text = "";
            email.Text = "";
            cnic.Text = "";
            selectedCustomerId = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select an image";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(openFileDialog.FileName);
                pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox.Image = null;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Manager manager = new Manager();
            manager.Show();
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void name_TextChanged(object sender, EventArgs e) { }
        private void CustomerDGV_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}