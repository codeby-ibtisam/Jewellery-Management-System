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
    public partial class ManagerPass : Form
    {
        public ManagerPass()
        {
            InitializeComponent();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            All All = new All();
            All.Show();
            this.Close(); // Clos
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (PasswordTb.Text == "" || UnameTb.Text == "")
            {
                MessageBox.Show("Enter Username & Password");
            }
            else if (UnameTb.Text == "Manager" && PasswordTb.Text == "FezanChaudhry")
            {
                Manager Obj = new Manager();
                Obj.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Wrong Username or Password");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTb.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}
