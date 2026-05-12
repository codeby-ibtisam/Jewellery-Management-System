using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JewelleryShop
{
    public partial class Manager : Form
    {
        public Manager()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ImageForm ImageForm = new ImageForm();
            ImageForm.Show();
            this.Close(); // Clos
        }

        private void button4_Click(object sender, EventArgs e)
        {
            InvForm Inventory = new InvForm();
            Inventory.Show();
            this.Close(); // Clos
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            ManagerPass managerPass = new ManagerPass();
            managerPass.Show();  // ✅ Correct — use the object you just created
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        
        {
            EmployeeDetail EmployeeDetail = new EmployeeDetail();
            EmployeeDetail.Show();
            this.Close(); // Clos
        }
    }
}
