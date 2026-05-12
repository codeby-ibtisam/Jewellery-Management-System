using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace JewelleryShop
{
    public partial class Display : Form
    {
        public Display()
        {
            InitializeComponent();
            this.Load += Display_Load;
            btnAddImage.Click += btnAddImage_Click;  // Attach button click
        }

        private void Display_Load(object sender, EventArgs e)
        {
            cmbPictureBoxTarget.Items.AddRange(new string[]
            {
                "P1", "P2", "P3", "P4", "P5",
                "P6", "P7", "P8", "P9", "P10"
            });

            if (cmbPictureBoxTarget.Items.Count > 0)
                cmbPictureBoxTarget.SelectedIndex = 0;
        }

        private void btnAddImage_Click(object sender, EventArgs e)
        {
            string selectedBoxName = cmbPictureBoxTarget.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedBoxName))
            {
                MessageBox.Show("Please select a PictureBox (P1 to P10).");
                return;
            }

            PictureBox targetPictureBox = this.Controls.Find(selectedBoxName, true).FirstOrDefault() as PictureBox;

            if (targetPictureBox == null)
            {
                MessageBox.Show("Selected PictureBox not found.");
                return;
            }

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select an Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (targetPictureBox.Image != null)
                        targetPictureBox.Image.Dispose();

                    targetPictureBox.Image = Image.FromFile(openFileDialog.FileName);
                    targetPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        // Empty handlers to resolve errors from Designer
        private void P1_Click(object sender, EventArgs e) { }
        private void P2_Click(object sender, EventArgs e) { }
        private void P3_Click(object sender, EventArgs e) { }
        private void P4_Click(object sender, EventArgs e) { }
        private void P5_Click(object sender, EventArgs e) { }
        private void P6_Click(object sender, EventArgs e) { }
        private void P7_Click(object sender, EventArgs e) { }
        private void P8_Click(object sender, EventArgs e) { }
        private void P9_Click(object sender, EventArgs e) { }
        private void P10_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) => Application.Exit();

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            All allForm = new All();
            allForm.Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            string selectedBoxName = cmbPictureBoxTarget.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedBoxName))
            {
                MessageBox.Show("Please select a PictureBox (P1 to P10).");
                return;
            }

            PictureBox targetPictureBox = this.Controls.Find(selectedBoxName, true).FirstOrDefault() as PictureBox;

            if (targetPictureBox == null)
            {
                MessageBox.Show("Selected PictureBox not found.");
                return;
            }

            if (targetPictureBox.Image != null)
            {
                targetPictureBox.Image.Dispose();
                targetPictureBox.Image = null;
            }
            else
            {
                MessageBox.Show("There is no image to remove in the selected PictureBox.");
            }
        }
    }
}
