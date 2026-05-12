using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace JewelleryShop
{
    public partial class Attendance : Form
    {
        string connStr = "server=localhost;user=root;password=fezanchaudhry;database=gulfishan_jewellers;";

        public Attendance()
        {
            InitializeComponent();
        }

        private void Attendance_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Present", "Absent", "Leave" });
            LoadAttendance();
        }

        // Save attendance
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtEmployee.Text.Trim();
            string status = cmbStatus.SelectedItem?.ToString();
            string date = dtpDate.Value.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Please enter employee name and select status.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = "INSERT INTO attendance (employee_name, attendance_date, status) VALUES (@name, @date, @status)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Attendance saved successfully.");
                LoadAttendance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // Search by date
        private void btnSearchByDate_Click(object sender, EventArgs e)
        {
            SearchByDate();
        }

        // Search by employee name
        private void btnSearchByName_Click(object sender, EventArgs e)
        {
            string searchName = txtEmployee.Text.Trim();

            if (string.IsNullOrEmpty(searchName))
            {
                MessageBox.Show("Please enter employee name to search.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            id, 
                            employee_name AS 'Employee Name', 
                            DATE_FORMAT(attendance_date, '%Y-%m-%d') AS 'Date', 
                            status AS 'Status' 
                        FROM attendance 
                        WHERE employee_name LIKE @name";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", "%" + searchName + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count == 0)
                            MessageBox.Show("No records found for this employee.");

                        dataGridView.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        // Search method shared by both date search buttons
        private void SearchByDate()
        {
            string selectedDate = dtpDate.Value.Date.ToString("yyyy-MM-dd");

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            id, 
                            employee_name AS 'Employee Name', 
                            DATE_FORMAT(attendance_date, '%Y-%m-%d') AS 'Date', 
                            status AS 'Status' 
                        FROM attendance 
                        WHERE DATE(attendance_date) = @date";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@date", selectedDate);

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count == 0)
                            MessageBox.Show($"No records found for {selectedDate}.");

                        dataGridView.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        // Load all attendance
        private void LoadAttendance()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            id, 
                            employee_name AS 'Employee Name', 
                            DATE_FORMAT(attendance_date, '%Y-%m-%d') AS 'Date', 
                            status AS 'Status' 
                        FROM attendance 
                        ORDER BY attendance_date DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            EmployeeDetail employeeDetail = new EmployeeDetail();
            employeeDetail.Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Optional UI
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Unified btnSearch handler (optional)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchByDate();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            // Get the ID of the selected row
            int selectedId = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["id"].Value);

            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        string query = "DELETE FROM attendance WHERE id = @id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Record deleted successfully.");
                    LoadAttendance();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete failed: " + ex.Message);
                }
            }
        }
    }
}
