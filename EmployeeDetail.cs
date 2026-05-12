using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.ComponentModel;

namespace JewelleryShop
{
    public partial class EmployeeDetail : Form
    {
        private int selectedEmployeeId = 0;
        private DataTable employeeTable;

        public EmployeeDetail()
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

        private void EmployeeDetail_Load(object sender, EventArgs e)
        {
            Populate();
            ADGV.CellClick += ADGV_CellClick;
        }

        private void Populate()
        {
            try
            {
                string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "SELECT * FROM Employee_Details";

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
                    employeeTable = new DataTable();
                    sda.Fill(employeeTable);

                    // Clear any existing sort and rebind
                    ADGV.DataSource = null;
                    ADGV.DataSource = employeeTable;

                    // Set sort glyph
                    if (ADGV.Columns.Contains("Name"))
                    {
                        ADGV.Columns["Name"].HeaderCell.SortGlyphDirection =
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
            Populate();
        }

        private void AddBtn_Click(object sender, EventArgs e)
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
                    string query = "INSERT INTO Employee_Details (`Name`, Contact, Email, CNIC) VALUES (@Name, @Contact, @Email, @CNIC)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", name.Text);
                    cmd.Parameters.AddWithValue("@Contact", contact.Text);
                    cmd.Parameters.AddWithValue("@Email", email.Text);
                    cmd.Parameters.AddWithValue("@CNIC", cnic.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee Added Successfully!");
                }
                Populate();
                ResetFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding employee: " + ex.Message);
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to update.");
                return;
            }

            try
            {
                string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                using (MySqlConnection con = new MySqlConnection(conString))
                {
                    con.Open();
                    string query = "UPDATE Employee_Details SET `Name`=@Name, Contact=@Contact, Email=@Email, CNIC=@CNIC WHERE Employee_ID=@ID";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", name.Text);
                    cmd.Parameters.AddWithValue("@Contact", contact.Text);
                    cmd.Parameters.AddWithValue("@Email", email.Text);
                    cmd.Parameters.AddWithValue("@CNIC", cnic.Text);
                    cmd.Parameters.AddWithValue("@ID", selectedEmployeeId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee Updated Successfully!");
                }
                Populate();
                ResetFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating employee: " + ex.Message);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an employee to delete.");
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this employee?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string conString = "server=localhost;user id=root;password=fezanchaudhry;database=Gulfishan_Jewellers";
                    using (MySqlConnection con = new MySqlConnection(conString))
                    {
                        con.Open();
                        string query = "DELETE FROM Employee_Details WHERE Employee_ID = @ID";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@ID", selectedEmployeeId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            MessageBox.Show("Employee Deleted Successfully!");
                        else
                            MessageBox.Show("Failed to delete employee. Please try again.");
                    }
                    Populate();
                    ResetFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting employee: " + ex.Message);
                }
            }
        }

        private void ADGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && ADGV.Rows[e.RowIndex].Cells["Employee_ID"].Value != null)
            {
                DataGridViewRow row = ADGV.Rows[e.RowIndex];
                selectedEmployeeId = Convert.ToInt32(row.Cells["Employee_ID"].Value);
                name.Text = row.Cells["Name"].Value?.ToString();
                contact.Text = row.Cells["Contact"].Value?.ToString();
                email.Text = row.Cells["Email"].Value?.ToString();
                cnic.Text = row.Cells["CNIC"].Value?.ToString();
            }
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            ResetFields();
        }

        private void ResetFields()
        {
            name.Text = "";
            contact.Text = "";
            email.Text = "";
            cnic.Text = "";
            selectedEmployeeId = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Attendance attendance = new Attendance();
            attendance.Show();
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
        private void contact_TextChanged(object sender, EventArgs e) { }
        private void email_TextChanged(object sender, EventArgs e) { }
        private void cnic_TextChanged(object sender, EventArgs e) { }
    }
}