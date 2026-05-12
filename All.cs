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
    public partial class All : Form
    {
        public All()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Login Login = new Login();
            Login.Show();
            this.Close(); // Clos
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Display Display = new Display();
            Display.Show();
            this.Close(); // Clo
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManagerPass ManagerPass = new ManagerPass();
            ManagerPass.Show();
            this.Close(); // Clo
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void All_Load(object sender, EventArgs e)
        {

        }
    }
}
